using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Zenith.Enums;
using Zenith.Models;
using Zenith.Models.Dto;
using Zenith.Services.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;
namespace Zenith.Services.Implementations
{
    public class UserService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ApplicationDbContext context) : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
       
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;

        private readonly ApplicationDbContext _context = context;

        public IQueryable<UserDto>? GetAllUsersInfo(string? search)
        {
            
            var allUsers = (
                    from user in _context.Users
                    join userRole in _context.UserRoles on user.Id equals userRole.UserId
                    join role in _context.Roles on userRole.RoleId equals role.Id
                    select new { user, role });

            if (!string.IsNullOrWhiteSpace(search))
            {
                allUsers = allUsers.Where(x =>
                    x.user.IDNumber.Contains(search) ||
                    x.user.Surname.Contains(search) ||
                    _context.Accounts.Any(a =>
                        a.UserId == x.user.Id &&
                        a.AccountNumber.Contains(search)));
            }

            return allUsers.Select(x => new UserDto
            {
                UserId = x.user.Id,
                Role = x.role.Name ?? "",
                Title = x.user.Title,
                FirstName = x.user.FirstName,
                Surname = x.user.Surname,
                Email = x.user.Email ?? "",
                Address = x.user.Address ?? "",
                PhoneNumber = x.user.PhoneNumber ?? "",
                IDNumber = x.user.IDNumber ?? "",
                DateCreated = x.user.DateCreated
            });

        }

        public IQueryable<string>? GetActiveUsers()
        {
            var startOfMonth = new DateTime(
                                DateTime.Now.Year,
                                DateTime.Now.Month,
                                1);
            var activeUsers = (from t in _context.Transactions
                               join a in _context.Accounts
                                   on t.AccountId equals a.AccountId
                               where t.TransactionDate >= startOfMonth
                               select a.UserId)
                                .Distinct();
                                

            return activeUsers;
        }
        public IQueryable<string>? GetNumUserType(string type)
        {
            var userType = GetAllUsersInfo(null)
                            .Where(u => u.Role == type)
                            .Select(u => u.UserId);
            return userType;
        }
        public async Task<IdentityResult> CreateCustomerAsync(RegisterDto registerDto)
        {

            var existingUser = _userManager.Users.FirstOrDefault(u => u.IDNumber == registerDto.IDNumber || u.Email == registerDto.Email);


            if (existingUser != null)
            {
                var errors = new List<IdentityError>();
                if (existingUser.IDNumber == registerDto.IDNumber)
                {

                    errors.Add(new IdentityError
                    {
                        Code = "DuplicateIdNumber",
                        Description = "A user with this ID Number already exists."
                    });

                }


                if (existingUser.Email == registerDto.Email)
                {
                    errors.Add(new IdentityError
                    {
                        Code = "DuplicateEmail",
                        Description = "A user with this email address already exists."
                    });
                }
                return IdentityResult.Failed([.. errors]);
            }



            var user = new ApplicationUser
            {
                Title = registerDto.Title,
                FirstName = registerDto.FirstName,
                Surname = registerDto.Surname,
                IDNumber = registerDto.IDNumber,
                UserName = registerDto.Email,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                Address = registerDto.Address,
                DateCreated = DateTime.UtcNow


            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (result.Succeeded)
            {

                await _userManager.AddToRoleAsync(user, "punter");
             
            }
            return result;
            
        }

        public async Task<SignInResult> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null)
                return SignInResult.Failed;

            return await _signInManager.PasswordSignInAsync(user, loginDto.Password, loginDto.RememberMe, false);
        }


        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<UserInfoDto?> GetSignedInUserInfoAsync(ClaimsPrincipal userPrincipal) 
        {
           
            var user = await _userManager.GetUserAsync(userPrincipal);

            if (user == null)
            {
                return null;
            }


            var roles = await _userManager.GetRolesAsync(user);

            var isAdmin = roles.Contains("admin");
            var role = isAdmin ? "admin" : roles.FirstOrDefault() ?? "";

            if (user.Title == TitleType.None)
            {

                return new UserInfoDto
                {
                    Role = role,
                    FullName = user.FirstName + " " + user.Surname,
                };
            }
            return new UserInfoDto
            {
                Role = role,
                FullName = user.Title + " " + user.FirstName + " " + user.Surname,
            };


        }

        public async Task<IList<string>> GetUserRolesAsync(ApplicationUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }
        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }
        public async Task<ApplicationUser?> GetUserByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<UserDto?> GetFullUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                FirstName = user.FirstName,
                Surname = user.Surname,
                Email = user.Email,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber,
                IDNumber = user.IDNumber,
                Title = user.Title,
                DateCreated = user.DateCreated,
                Role = roles.FirstOrDefault() ?? ""
            };
        }

        public async Task<IdentityResult> AdminUpdateUserAsync(UserDto editedUser)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => u.IDNumber == editedUser.IDNumber);

            // Changing user
            appUser.Title = editedUser.Title;
            appUser.FirstName = editedUser.FirstName;
            appUser.Surname = editedUser.Surname;
            appUser.UserName = editedUser.Email;
            appUser.Email = editedUser.Email;
            appUser.PhoneNumber = editedUser.PhoneNumber;
            appUser.Address = editedUser.Address;
            appUser.DateUpdated = DateTime.UtcNow;


            return await _userManager.UpdateAsync(appUser);
        }
        public async Task<IdentityResult> UpdateUserAsync(ClaimsPrincipal User, UserDto editedUser)
        {
            var appUser = await _userManager.GetUserAsync(User);

            var existingUser = await _userManager.FindByEmailAsync(editedUser.Email);

            if (existingUser != null && existingUser.Id != appUser.Id)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateEmail",
                    Description = "Email already exists" + appUser.ToString()

                });
            }

            // Changing signed in user
            appUser.FirstName = editedUser.FirstName;
            appUser.Surname = editedUser.Surname;
            appUser.UserName = editedUser.Email;
            appUser.Email = editedUser.Email;
            appUser.PhoneNumber = editedUser.PhoneNumber;
            appUser.Address = editedUser.Address;

            return await _userManager.UpdateAsync(appUser);
        }

        [HttpPost]
        public async Task<IdentityResult> DeleteUserAsync(string email) 
        {

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "User not found"
                });
            }

            var hasOpenAccounts = await _context.Accounts.AnyAsync(a => a.UserId == user.Id && a.IsClosed == false);

            if (hasOpenAccounts)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "OpenAccounts",
                    Description = $"User: {user.FirstName} {user.Surname} has open accounts."
                });
            }

            return await _userManager.DeleteAsync(user);

        }

    }

}

