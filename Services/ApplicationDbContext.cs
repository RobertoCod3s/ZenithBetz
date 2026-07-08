using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Zenith.Models;
using Zenith.Models.View;

namespace Zenith.Services
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Bet> Bets { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Market> Markets { get; set; }
        public DbSet<Selection> Selection { get; set; }
        public DbSet<SportEvent> SportEvents { get; set; }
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

            //Setting View Precision Values

            builder.Entity<AccountBalanceView>(entity =>
            {
                entity.Property(e => e.Balance).HasPrecision(18, 2);
                entity.Property(e => e.TotalCredits).HasPrecision(18, 2);
                entity.Property(e => e.TotalDebits).HasPrecision(18, 2);
            });

            builder.Entity<BetView>(entity =>
            {
                entity.Property(e => e.Odds).HasPrecision(10, 2);
                entity.Property(e => e.PayoutAmount).HasPrecision(18, 2);
                entity.Property(e => e.Stake).HasPrecision(18, 2);
            });

            //Configuration for Cascading Delets Of Events and Selection
            //Cant Delete Selection or event if Bet exists
            builder.Entity<Bet>()
                .HasOne(b => b.Event)
                .WithMany()
                .HasForeignKey(b => b.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Bet>()
                .HasOne(b => b.Selection)
                .WithMany()
                .HasForeignKey(b => b.SelectionId)
                .OnDelete(DeleteBehavior.Restrict);


        }

    }
}
