using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Zenith.Models;
using Zenith.Models.Dto;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace Zenith.Services.Interfaces
{
    public interface IUserService
    {
        Task<IdentityResult> CreateCustomerAsync(RegisterDto dto);
        Task<SignInResult> LoginAsync(LoginDto loginDto);
        Task<UserInfoDto?> GetSignedInUserInfoAsync(ClaimsPrincipal userPrincipal);
        IQueryable<UserDto>? GetAllUsersInfo(string? search);
        IQueryable<string>? GetActiveUsers();
        IQueryable<string>? GetNumUserType(string type);
        Task<IList<string>> GetUserRolesAsync(ApplicationUser user);
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
        Task<ApplicationUser?> GetUserByIdAsync(string id);
        Task<UserDto?> GetFullUserByEmailAsync(string email);
        Task LogoutAsync();
        Task<IdentityResult> AdminUpdateUserAsync(UserDto editedUser);
        Task<IdentityResult> UpdateUserAsync(ClaimsPrincipal User, UserDto editedUser);

        Task<IdentityResult> DeleteUserAsync(string email);
    }

}
