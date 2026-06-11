using System.ComponentModel.DataAnnotations;
using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class RegisterDto
    {
        public TitleType Title { get; set; } = TitleType.None;

        [Required(ErrorMessage = "The First Name field is required"), MaxLength(100)]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "The Last Name field is required"), MaxLength(100)]
        public string Surname { get; set; } = "";

        [Required(ErrorMessage = "Your ID Number is required"), StringLength(13, MinimumLength = 13), RegularExpression(@"^\d{13}$", ErrorMessage = "ID Number must be 13 digits")]
        public string IDNumber { get; set; } = ""; 

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage = "The format of the Phone Number is not valid"), MaxLength(20)]
        public string? PhoneNumber { get; set; } //Phone number is optional

        [Required, MaxLength(200)]
        public string Address { get; set; } = "";

        [Required, MaxLength(100)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "The Confirm Password field is required")]
        [Compare("Password", ErrorMessage = "Confirm Password and Password do not match")]
        public string ConfirmPassword { get; set; } = "";

    }
}

