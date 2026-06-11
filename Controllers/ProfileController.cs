using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Services.Interfaces;


namespace Zenith.Controllers
{
    public class ProfileController(IUserService userService, ILogger<ProfileController> logger) : Controller
    {
        private readonly IUserService _userService = userService;
        private readonly ILogger<ProfileController> _logger = logger;


        // GET: Profile/Register
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (!ModelState.IsValid) 
            {
                
                _logger.LogError("ModelState not valid");
                return View(registerDto);
            }
            var createCustomerResult = await _userService.CreateCustomerAsync(registerDto);

            if (!createCustomerResult.Succeeded)
            {
                foreach (var error in createCustomerResult.Errors)
                {

                    if (error.Code == "DuplicateIdNumber")
                    {
                        ModelState.AddModelError("IDNumber", error.Description);
                    }
                    else if(error.Code == "DuplicateEmail")
                    {
                        ModelState.AddModelError("Email", error.Description);
                    }
                    else
                    {
                        ModelState.AddModelError("", error.Description);
                    }

                }


                return View(registerDto);
            }

            //Login for user using registerDto
            var loginDto = new LoginDto
            {
                Email = registerDto.Email,
                Password = registerDto.Password,
            };

            var loginResult = await _userService.LoginAsync(loginDto);
            if (loginResult.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid login attempt";
            }


            return RedirectToAction("Index", "Home");

        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return View(loginDto);
            }

            var loginResult = await _userService.LoginAsync(loginDto);
            if (loginResult.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid login attempt";
            }

            return View(loginDto);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _userService.LogoutAsync();

            return RedirectToAction("Index", "Home");
        }




    }
}
