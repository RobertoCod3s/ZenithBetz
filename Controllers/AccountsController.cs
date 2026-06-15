using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zenith.Enums;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Services;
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

    }
}
