using Microsoft.AspNetCore.Mvc;
using Zenith.Enums;
using Zenith.Models.Dto;
using Zenith.Models.View;
using Zenith.Services.Interfaces;

namespace Zenith.Controllers
{
    public class AccountsController(IAccountService accountService, IUserService userService, ITransactionService txnService, IBetService betService) : Controller
    {
        private readonly IAccountService _accountService = accountService;
        private readonly IUserService _userService = userService;
        private readonly ITransactionService _txnService = txnService;
        private readonly IBetService _betService = betService;


        public async Task<IActionResult> Create(string email) 
        {

            var user = await _userService.GetUserByEmailAsync(email);

            var dto = new CreateAccountDto
            {
                UserId = user.Id,
                UserEmail = email
            };


            var categories = CategoryProvider.Categories
                    .ToDictionary(
                        k => ((int)k.Key).ToString(),   //enum → string
                        v => v.Value
                    );

            ViewBag.Categories = categories;

            return View(dto);
        }

        [HttpPost]
        public async Task <IActionResult> Create(CreateAccountDto newAccount) 
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid input";
                ViewBag.Categories = CategoryProvider.Categories
                .ToDictionary(
                    k => ((int)k.Key).ToString(),
                    v => v.Value
                );
                return View(newAccount);
            }

            var res = await _accountService.CreateAccountAsync(newAccount);

            if(!res.Succeeded) 
            {
                foreach(var error in res.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                ViewBag.Categories = CategoryProvider.Categories
                .ToDictionary(
                    k => ((int)k.Key).ToString(),
                    v => v.Value
                );
                return View(newAccount);
            }

            TempData["SuccessMessage"] = "Account created successfully";
            var user = await _userService.GetUserByIdAsync(newAccount.UserId);
            
            return RedirectToAction("Details", "User", new { Email = user.Email });
            
        }

        public async Task<IActionResult> Details(string email, int accountId) 
        {
            if(accountId < 0 ) 
            {
                return RedirectToAction("Details", "User", new { Email = email });
            }
            var account = await _accountService.GetUserAccountAsync(accountId);
            var accountBalanceDetails = await _accountService.GetAccountBalance(accountId);
            var txnList = await _txnService.GetAccountTransactionsAsync(accountId);
            var betList = await _betService.GetAccountBetsListAsync(accountId);

            AccountDetailsView model = new AccountDetailsView 
            { 
                Account = account, 
                Balance = accountBalanceDetails,
                Transactions = txnList,
                Bets = betList
            };
            return View(model);
        }

        public async Task<IActionResult> Edit(int AccountId)
        {
            ViewBag.Categories = CategoryProvider.Categories
               .ToDictionary(
                   k => ((int)k.Key).ToString(),
                   v => v.Value
               );
            var account = await _accountService.GetUserAccountAsync(AccountId);
            AccountDto model = new AccountDto
            {
                UserId = account?.UserId,
                AccountId = account.AccountId,
                AccountName = account.AccountName,
                AccountNumber = account.AccountNumber,
                AccountType = account.AccountType,
                Category = account.Category,
                Balance = account.Balance,
                IsClosed = account.IsClosed,
                DateCreated = account.DateCreated,
                DateUpdated = account.DateUpdated,
                DateClosed = account.DateClosed
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AccountDto editAcc)
        {
            ViewBag.Categories = CategoryProvider.Categories
               .ToDictionary(
                   k => ((int)k.Key).ToString(),
                   v => v.Value
               );

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Something Went Wrong With Edited Details";
               
                return View(editAcc);
            }

            var res = await _accountService.UpdateAccountAsync(editAcc);

            if(!res.Succeeded)
            {

                TempData["ErrorMessage"] = string.Join(", ", res.Errors.Select(e => e.Description));
            }
            else
            {
                TempData["SuccessMessage"] = "Account updated successfully";
            }

            

            return RedirectToAction("Details", "Accounts", new { AccountId = editAcc.AccountId });

            
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            //delAcc.AccountId = id;

            if(!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Something Went Wrong With Details To Delete";
                return RedirectToAction("Details", "Accounts", new { AccountId = id });

            }

            var res = await _accountService.DeleteAccountAsync(id);

            if (!res.Succeeded)
            {
                TempData["ErrorMessage"] = string.Join(", ", res.Errors.Select(e => e.Description));
                return RedirectToAction("Details", "Accounts", new { AccountId = id });
            }
            
            TempData["SuccessMessage"] = "Account deleted successfully";
            return RedirectToAction("Details", "Accounts", new { AccountId = id });

        }


    }
}
