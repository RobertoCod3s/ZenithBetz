using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Zenith.Enums;

namespace Zenith.Models.Dto
{
    public class AccountDto
    {
        public required string UserId { get; set; }
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Account Number is required"), MaxLength(20)]
        public string AccountNumber { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = "Account Name cannot exceed 50 characters")]
        public string AccountName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Account Type is required")]
        public AccountType AccountType { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [MaxLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
        public string Category { get; set; } = "";

        [Precision(18, 2)]
        public decimal Balance { get; set; }

        public bool IsClosed { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime? DateUpdated { get; set; }

        public DateTime? DateClosed { get; set; }

        //Field Used To Pass 
        public string UserEmail { get; set; }
    }
}