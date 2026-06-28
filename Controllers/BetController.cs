using Microsoft.AspNetCore.Mvc;
using Zenith.Models.Dto;
using Zenith.Services.Interfaces;

public class BetController(IBetService betService) : Controller
{
    private readonly IBetService _betService = betService;

    public async Task<IActionResult> Index(int accountId)
    {
        var bets = await _betService.GetAccountBetsListAync(accountId);

        ViewBag.AccountId = accountId;

        return View(bets);
    }

    public IActionResult Create(int accountId)
    {
        CreateBetDto model = new CreateBetDto
        {
            AccountId = accountId
        };
        ViewBag.Targets = 
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateBetDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var result =
            await _betService
                .CreateBet(dto);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] =
                result.Errors.First().Description;

            return View(dto);
        }

        TempData["SuccessMessage"] =
            "Bet created successfully";

        return RedirectToAction(
            nameof(Index),
            new { accountId = dto.AccountId });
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
    public async Task<IActionResult> Edit(
        EditBetDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var result =
            await _betService
                .UpdateBetAsync(dto);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] =
                result.Errors.First().Description;

            return View(dto);
        }

        TempData["SuccessMessage"] =
            "Bet updated successfully";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id,
        int accountId)
    {
        var result =
            await _betService
                .DeleteBetAsync(id);

        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] =
                result.Errors.First().Description;
        }
        else
        {
            TempData["SuccessMessage"] =
                "Bet deleted successfully";
        }

        return RedirectToAction(
            nameof(Index),
            new { accountId });
    }
}