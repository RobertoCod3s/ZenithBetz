using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Zenith.Enums;
using Zenith.Models.Dto;
using Zenith.Models.View;
using Zenith.Services;
using Zenith.Services.Implementations;
using Zenith.Services.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Zenith.Controllers
{
    public class UserController(ApplicationDbContext context, IUserService userService, IAccountService accountService) : Controller
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IUserService _userService = userService;
        private readonly IAccountService _accountService = accountService;
        private readonly int pageSize = 5;
        public async Task<IActionResult> Index(int pageIndex, string? search)
        {
           /* var usersQuery = (
                    from user in _context.Users
                    join userRole in _context.UserRoles on user.Id equals userRole.UserId
                    join role in _context.Roles on userRole.RoleId equals role.Id
                    select new UserDto
                    {

                        Role = role.Name ?? "",
                        Title = user.Title,
                        FirstName = user.FirstName,
                        Surname = user.Surname,
                        Email = user.Email ?? "",
                        Address = user.Address ?? "",
                        PhoneNumber = user.PhoneNumber ?? "",
                        IDNumber = user.IDNumber ?? "",
                        DateCreated = user.DateCreated

                    }
                );*/

            var usersQuery = _userService.GetAllUsersInfo(search);

            //Search functionality
            if (search != null)
            {
                usersQuery = usersQuery.Where(u => u.IDNumber.Contains(search) 
                                            || u.Surname.Contains(search)
                                            || _context.Accounts.Any(a => a.UserId == u.UserId && a.AccountNumber.Contains(search))
                                            );
                int numSearchResults = usersQuery.Count();
                ViewData["Search Results Length"] = numSearchResults;
            }
            else
            {
                _ = usersQuery.OrderByDescending(u => u.DateCreated);
            }

            //Pagination functionality
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }

            decimal count = usersQuery.Count(); //Total number of users
            int totalPages = (int)Math.Ceiling(count / pageSize);

            usersQuery = usersQuery.Skip((pageIndex - 1) * pageSize).Take(pageSize);

            var users = await usersQuery.ToListAsync(); 

            ViewData["PageIndex"] = pageIndex; //Pass the current page index to the view
            ViewData["TotalPages"] = totalPages; //Pass the total number of pages to the view
            ViewData["Search"] = search ?? ""; //?? means if search is null, pass an empty string, otherwise pass the value of search
            

            return View(users);
        }

        public async Task<IActionResult> Create(string email)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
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
                    else if (error.Code == "DuplicateEmail")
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

            return RedirectToAction("Index", "Home");

        }

        public async Task<IActionResult> Details(string email)
        {
            ViewBag.Categories = CategoryProvider.Categories;
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Index");
            }

            var user = await _userService.GetFullUserByEmailAsync(email);

            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found";
                return RedirectToAction("Index");
            }

            var accounts = await _accountService.GetUserAccountsListAsync(user);

            UserAccountsView userAccounts = new UserAccountsView
            {
                User = user,
                Accounts = accounts,
            };

            return View(userAccounts);
        }
        public async Task<IActionResult> Edit(string email)
        {
            var user = await _userService.GetFullUserByEmailAsync(email);

            if (user == null)
            {
                return RedirectToAction("Index", "Users");
            }

            

            return View(user);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserAccountsView userAccounts)
        {
            UserDto? editedUser = userAccounts.User;
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid input";
                return RedirectToAction("Details", new { email = editedUser.Email });
            }
            else if(editedUser == null)
            {
                TempData["ErrorMessage"] = "Edited User Is Null";
                return RedirectToAction("Details", new { email = editedUser.Email });
            }
            var result = await _userService.AdminUpdateUserAsync(editedUser);
            
            if (!result.Succeeded) 
            {
                TempData["ErrorMessage"] = "An error occured: " + string.Join(", ", result.Errors.Select(e => e.Description));
                return RedirectToAction("Details", new { email = editedUser.Email });
            }

            TempData["SuccessMessage"] = "User updated successfully";

            return RedirectToAction("Details", new { email = editedUser.Email });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string emailToDel)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid Email";
                return RedirectToAction("Details", new { email = emailToDel });
            }
            var result = await _userService.DeleteUserAsync(emailToDel);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "An error occured: " + string.Join(", ", result.Errors.Select(e => e.Description));
                return RedirectToAction("Details", new { email = emailToDel });
            }

            TempData["SuccessMessage"] = "User deleted successfully";

            return RedirectToAction("Index", "User");
        }


    }
}
