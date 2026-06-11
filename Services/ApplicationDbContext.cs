using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Zenith.Models;

namespace Zenith.Services
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Models.Account> Accounts { get; set; }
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


        }

    }
}
