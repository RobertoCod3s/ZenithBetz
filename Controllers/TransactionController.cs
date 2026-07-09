using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Zenith.Enums;
using Zenith.Models.Dto;
using Zenith.Services.Interfaces;

namespace Zenith.Controllers
{
    public class TransactionController(ITransactionService transactionService, IAccountService accountService) : Controller
    {
        private readonly ITransactionService _txnService = transactionService;
        private readonly IAccountService _accService = accountService;

        // GET
        public async Task<IActionResult> Index(int accountId)
        {
            var txns = await _txnService.GetAccountTransactionsAsync(accountId);

            ViewBag.AccountId = accountId;

            return View(txns);
        }

        // GET
        public async Task<IActionResult> Create(int accountId, TxnType txnType)
        {
            var acc = await _accService.GetUserAccountAsync(accountId);

            ViewBag.Balance = acc.Balance;

            string txnRef = $"U:{acc.UserId}.{acc.AccountNumber}";

            CreateTxnDto model = new CreateTxnDto
            {
                AccountId = accountId
                ,
                Type = txnType
                ,
                TxnRef = txnRef

            };

            return View(model);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Create(CreateTxnDto dto)
        {
            var acc = await _accService.GetUserAccountAsync(dto.AccountId);
            if (!ModelState.IsValid) 
            {
                TempData["ErrorMessage"] = "Something Went Wrong";
                ViewBag.Balance = acc.Balance;
                return View(dto);
            }
          


            var result = await _txnService.CreateTransactionAsync(dto);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.Errors.First().Description;
                ViewBag.Balance = acc.Balance;
                return View(dto);
            }

            TempData["SuccessMessage"] = "Transaction created successfully.";

            return RedirectToAction(
                "Details", "Accounts", new { accountId = dto.AccountId });
        }

        public async Task<IActionResult> Details(int txnId)
        {
            var txn = await _txnService.GetTransactionByIdAsync(txnId);

            if (txn == null)
                return NotFound();

            return View(txn);
        }

        // GET
        public async Task<IActionResult> Edit(int txnId)
        {
            var txn = await _txnService.GetTransactionByIdAsync(txnId);

            if (txn == null)
                return NotFound();

            return View(txn);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Edit(TxnDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await _txnService.UpdateTransactionAsync(dto);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.Errors.First().Description;

                return View(dto);
            }

            TempData["SuccessMessage"] = "Transaction updated successfully.";

            return RedirectToAction(
                "Details", "Accounts", new { accountId = dto.AccountId });
        }



        // GET
        public async Task<IActionResult> Delete(int id)
        {
            var txn =
                await _txnService
                    .GetTransactionByIdAsync(id);

            if (txn == null)
                return NotFound();

            return View(txn);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Delete(int id, int accountId)
        {
            var result =
                await _txnService
                    .DeleteTransactionAsync(id);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] =
                    result.Errors.First().Description;
            }
            else
            {
                TempData["SuccessMessage"] =
                    "Transaction deleted successfully.";
            }

            return RedirectToAction(
                nameof(Index),
                new { accountId });
        }
    }
}