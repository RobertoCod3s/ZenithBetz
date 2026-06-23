using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Zenith.Models;
using Zenith.Models.View;

namespace Zenith.Services
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Bet> Bets { get; set; }
        public DbSet<BetTarget> BetTarget { get; set; }
        public DbSet<SportEvent> SportEvents { get; set; }
        public DbSet<CasinoGame> CasinoGames { get; set; }
        public DbSet<LottoDraw> Lotto { get; set; }

        //View Registering
        public DbSet<AccountBalanceView> AccountBalances { get; set; }
        public DbSet<BetView> BetView { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Unique constraint on IDNumber
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.IDNumber)
                .IsUnique();

            // FK relationship
            builder.Entity<Account>()
                .HasOne(a => a.User)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Acount Number unique
            builder.Entity<Account>()
            .HasIndex(a => a.AccountNumber)
            .IsUnique();

            //Decimal Precision Specifications
            // Configures the Bet entity in the EF Core model
            // 8 = total number of digits Example: 1234.1234
            builder.Entity<Bet>()
                .Property(b => b.Odds) 
                .HasPrecision(8, 4);


            // Configures the Stake property for Bet with 2 decimal places (cents)
            builder.Entity<Bet>()
                .Property(b => b.Stake)
                .HasPrecision(18, 2);


            // Configures CasinoGame entity Example max value: 0.9999
            // HouseEdge is a percentage between 0 and 1 (e.g., 0.0525 = 5.25%)
            builder.Entity<CasinoGame>()
                .Property(c => c.HouseEdge)
                .HasPrecision(5, 4);
             
            // Configures Transaction entity Standard: 2 decimal places
            builder.Entity<Transaction>()
                .Property(t => t.Amount)                
                .HasPrecision(18, 2);

            //View for account balance summary
            builder.Entity<AccountBalanceView>()
                    .HasNoKey()
                    .ToView("vw_AccountBalance");


            builder.Entity<BetView>(entity =>
            {
                entity.HasNoKey();              
                entity.ToView("vw_BetDetails"); 
            });


        }

    }
}
