using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Zenith.Enums;
using Zenith.Models.Dto;


namespace Zenith.Models
{
    [Index(nameof(UserId), nameof(AccountName), IsUnique = true)]
    public class Account
    {
        public int AccountId { get; set; }

        [Required, MaxLength(20)]
        public string AccountNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        public string AccountName { get; set; } = string.Empty;

        [Required]
        public AccountType AccountType { get; set; } = AccountType.General;

        [Required, MaxLength(50)]
        public string Category { get; set; } = "Main Wallet";

        [Required, Precision(18, 2)]
        public decimal Balance { get; set; } = 0;

        [Required]
        public bool IsClosed { get; set; } = false;

        public DateTime DateCreated { get; set; } = DateTime.Now;

        public DateTime? DateUpdated { get; set; }

        public DateTime? DateClosed { get; set; }

        // Relationship
        [Required]
        public required string UserId { get; set; }

        public ApplicationUser? User { get; set; }

        public ICollection<Transaction>? Transactions { get; set; } 

        public ICollection<Bet>? Bets { get; set; }
    }
} 