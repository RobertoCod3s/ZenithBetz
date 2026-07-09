using Zenith.Models;

namespace Zenith.Enums
{
    public static class CategoryProvider
    {
        public static readonly Dictionary<AccountType, List<CategoryItem>> Categories = new()
        {
            [AccountType.General] = new List<CategoryItem>
            {
                new CategoryItem { Name = "Wallet", Description = "Basic account for everyday use" },
                new CategoryItem { Name = "Bonus Wallet", Description = "Extra funds or rewards" },
                new CategoryItem { Name = "Emergency Fund", Description = "Reserved for unexpected situations" }
            },

            [AccountType.UseCase] = new List<CategoryItem>
            {
                new CategoryItem { Name = "Soccer", Description = "Funds for sports betting" },
                //new CategoryItem { Name = "Casino", Description = "Casino-based activities" },
                new CategoryItem { Name = "Lotto", Description = "Lottery entries and tickets" }
            },

            [AccountType.Strategy] = new List<CategoryItem>
            {
                    new CategoryItem { Name = "High Risk", Description = "Aggressive strategy with high volatility" },
                    new CategoryItem { Name = "Low Risk", Description = "Conservative strategy with stable returns" },
                    new CategoryItem { Name = "Martingale", Description = "Double bet after each loss" },
                    new CategoryItem { Name = "Flat Stake", Description = "Fixed betting amount each time" },
                    new CategoryItem { Name = "Kelly Criterion", Description = "Mathematical bet sizing strategy" }
                }
        };
    }
}