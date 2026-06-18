using Microsoft.AspNetCore.Mvc;
using Zenith.Enums;
using Zenith.Models.Dto;
using Zenith.Services.Interfaces;

namespace Zenith.Controllers
{
    public class AccountsController(IAccountService accountService, IUserService userService) : Controller
    {
        private readonly IAccountService _accountService = accountService;
        private readonly IUserService _userService = userService;

        public async Task<IActionResult> Create(string email) 
        {

            var user = await _userService.GetUserByEmailAsync(email);

            var dto = new CreateAccountDto
            {
                UserId = user.Id  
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

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Categories = CategoryProvider.Categories
               .ToDictionary(
                   k => ((int)k.Key).ToString(),
                   v => v.Value
               );
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, AccountDto editAcc)
        {
            ViewBag.Categories = CategoryProvider.Categories
               .ToDictionary(
                   k => ((int)k.Key).ToString(),
                   v => v.Value
               );
            editAcc.AccountId = id;

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Something Went Wrong With Edited Details";
               
                //return View(editAcc);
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

            return RedirectToAction("Details", "User", new { email = editAcc.UserEmail });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string email)
        {
            //delAcc.AccountId = id;

            if(!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Something Went Wrong With Details To Delete";
                return RedirectToAction("Details", "User", new { email = email });
            }

            var res = await _accountService.DeleteAccountAsync(id);

            if (!res.Succeeded)
            {
                TempData["ErrorMessage"] = string.Join(", ", res.Errors.Select(e => e.Description));
            }
            
            TempData["SuccessMessage"] = "Account deleted successfully";
            return RedirectToAction("Details", "User", new { email = email});

        }


    }
}
