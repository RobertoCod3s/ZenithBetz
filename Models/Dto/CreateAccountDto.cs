using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class CreateAccountDto
    {
        public required string AccountName { get; set; }

        public required AccountType AccountType { get; set; }

        public required string Category { get; set; }
    }
}
