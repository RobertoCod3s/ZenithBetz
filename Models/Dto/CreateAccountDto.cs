using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class CreateAccountDto
    {
        public string? UserId { get; set; }
        public string? UserEmail { get; set; }

        public string AccountName { get; set; } = string.Empty;

        public AccountType? AccountType { get; set; }

        public string Category { get; set; } = string.Empty;
    }
}
