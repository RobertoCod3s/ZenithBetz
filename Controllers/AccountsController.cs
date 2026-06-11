using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Zenith.Enums;
using Zenith.Models;
using Zenith.Services;
using Zenith.Services.Interfaces;

namespace Zenith.Controllers
{
    public class AccountsController(IAccountService accountService) : Controller
    {
        private readonly IAccountService accountService;

        public async Task<IActionResult> Create() 
        {

            var categories = CategoryProvider.Categories
                    .ToDictionary(
                        k => ((int)k.Key).ToString(),   //enum → string
                        v => v.Value
                    );

            ViewBag.Categories = categories;

            return View();
        }



    }
}
