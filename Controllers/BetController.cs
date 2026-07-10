using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zenith.Models.Dto;
using Zenith.Enums;
using Zenith.Services.Interfaces;

public class BetController(IBetService betService) : Controller
{
    private readonly IBetService _betService = betService;

    public async Task<IActionResult> Index(int accountId)
    {
        var bets = await _betService.GetAccountBetsListAsync(accountId);

        ViewBag.AccountId = accountId;

        return View(bets);
    }

    public async Task<IActionResult> Create(int accountId, string betType)
    {
        CreateBetDto model = new CreateBetDto
        {

            AccountId = accountId,
            BetType = betType,
            Events = await _betService.GetEventListAsync(betType)

        }; 
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetMarkets(int eventId)
    {
        var markets = await _betService
            .GetMarketsForEventListAsync(eventId);

        return Json(markets);
    }

    [HttpGet]
    public async Task<IActionResult> GetSelections(int marketId)
    {
        var selections = await _betService
            .GetSelectionsForMarketListAsync(marketId);

        return Json(selections);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBetDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] ="Something went wrong";
            dto.Events = await _betService.GetEventListAsync(dto.BetType);
            return View(dto);
        }
        if (dto.BetType == "Lotto")
        {
            var winningNumbers = Enumerable.Range(1, 36)
                                    .OrderBy(_ => Random.Shared.Next())
                                    .Take(5)
                                    .ToList();
            var areEqual = winningNumbers.OrderBy(x => x)
                    .SequenceEqual(dto.SelectedNumbers.OrderBy(x => x));

            if (areEqual) { 
                dto.result = Result.Win;
            }

            dto.result = Result.Loss;

        }

        var result = await _betService.CreateBet(dto);

        if (result == null)
        {
            result = IdentityResult.Failed(new IdentityError
            {
                Description = "Bet Type Error"
            });
        }
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.Errors.First().Description;
            dto.Events = await _betService.GetEventListAsync(dto.BetType);

            return View(dto);
        }

        TempData["SuccessMessage"] = "Bet created successfully";

        return RedirectToAction("Details", "Accounts", new { accountId = dto.AccountId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var bet = await _betService.GetFullBetByIdAsync(id);
        
        if (bet == null)
            return NotFound();

        

        return View(new EditBetDto
        {
            Id = bet.Id,
            AccountId = bet.AccountId,
            Stake = bet.Stake,
            Odds = bet.Odds,
            EventName = bet.Event?.Name,
            MarketName = bet.Market?.Name,
            SelectionName = bet.Selection?.Name,
            Result = bet.Result,
            DateCreated = bet.DateCreated,
            PayoutAmount = bet.PayoutAmount
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var bet = await _betService.GetFullBetByIdAsync(id);

        if (bet == null)
            return NotFound();

        var dto = new BetDetailsDto
        {
            Id = bet.Id,
            AccountId = bet.AccountId,
            EventName = bet.Event?.Name,
            MarketName = bet.Market?.Name,
            SelectionName = bet.Selection?.Name,
            Stake = bet.Stake,
            Odds = bet.Odds,
            Result = bet.Result,
            PayoutAmount = bet.PayoutAmount,
            DateCreated = bet.DateCreated,
            DateResolved = bet.DateResolved
        };

        return View(dto);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditBetDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }
        if(dto.Result != Result.Pending)
        {
            TempData["ErrorMessage"] = "Cant edit a bet that has been resulted";

            return RedirectToAction(
                "Details", "Accounts", new { accountId = dto.AccountId });
        }

        var result = await _betService.UpdateBetAsync(dto);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.Errors.First().Description;

            return View(dto);
        }

        TempData["SuccessMessage"] = "Bet updated successfully";

        return RedirectToAction(
                "Details", "Accounts", new { accountId = dto.AccountId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolve(int betId, Result result)
    {
        var resolveResult =
            await _betService.ResolveBetAsync(betId, result);

        if (!resolveResult.Succeeded)
        {
            TempData["ErrorMessage"] =
                resolveResult.Errors.First().Description;
        }
        else
        {
            TempData["SuccessMessage"] =
                "Bet resolved successfully.";
        }

        var bet = await _betService.GetFullBetByIdAsync(betId);

        return RedirectToAction(
            "Details",
            "Accounts",
            new { accountId = bet!.AccountId });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int accountId)
    {
        var result = await _betService.DeleteBetAsync(id);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.Errors.First().Description;
        }
        else
        {
            TempData["SuccessMessage"] = "Bet deleted successfully";
        }

        return RedirectToAction(
            nameof(Index),
            new { accountId });
    }
}