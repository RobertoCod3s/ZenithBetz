using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zenith.Models.Dto;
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
            TempData["ErrorMessage"] ="Something went wrong with the model";
            return View(dto);
        }
        IdentityResult result = null;
        if (dto.BetType == "Sport")
        {
            result = await _betService.CreateSportBet(dto);
        }

        if(result == null)
        {
            result = IdentityResult.Failed(new IdentityError
            {
                Description = "Bet Type Error"
            });
        }
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.Errors.First().Description;

            return View(dto);
        }

        TempData["SuccessMessage"] = "Bet created successfully";

        return RedirectToAction("Details", "Accounts", new { accountId = dto.AccountId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var bet =
            await _betService
                .GetBetByIdAsync(id);

        if (bet == null)
            return NotFound();

        return View(new EditBetDto
        {
            Id = bet.Id,
            Stake = bet.Stake,
            Odds = bet.Odds
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditBetDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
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