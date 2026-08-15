using PocketLedger.Entities;
using PocketLedger.Entities.Enums;

namespace PocketLedger.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Categories.Any())
        {
            return;
        }

        var categories = new List<Category>
        {
            new() { Name = "Maaş", Type = TransactionType.Income, Color = "#22C55E" },
            new() { Name = "Serbest Çalışma", Type = TransactionType.Income, Color = "#16A34A" },
            new() { Name = "Yiyecek", Type = TransactionType.Expense, Color = "#EF4444" },
            new() { Name = "Ulaşım", Type = TransactionType.Expense, Color = "#F97316" },
            new() { Name = "Kira", Type = TransactionType.Expense, Color = "#DC2626" },
            new() { Name = "Eğlence", Type = TransactionType.Expense, Color = "#A855F7" }
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        var salary = categories.First(c => c.Name == "Maaş");
        var freelance = categories.First(c => c.Name == "Serbest Çalışma");
        var food = categories.First(c => c.Name == "Yiyecek");
        var transport = categories.First(c => c.Name == "Ulaşım");
        var rent = categories.First(c => c.Name == "Kira");
        var entertainment = categories.First(c => c.Name == "Eğlence");

        var now = DateTime.UtcNow;
        var transactions = new List<Transaction>
        {
            // Ocak 2026
            Create(salary.Id, 4500m, TransactionType.Income, "Ocak maaşı", new DateTime(2026, 1, 1), now),
            Create(food.Id, 320.50m, TransactionType.Expense, "Market alışverişi", new DateTime(2026, 1, 5), now),
            Create(rent.Id, 1200m, TransactionType.Expense, "Daire kirası", new DateTime(2026, 1, 3), now),
            Create(transport.Id, 85m, TransactionType.Expense, "Metro kartı", new DateTime(2026, 1, 10), now),

            // Şubat 2026
            Create(salary.Id, 4500m, TransactionType.Income, "Şubat maaşı", new DateTime(2026, 2, 1), now),
            Create(freelance.Id, 800m, TransactionType.Income, "Yan proje", new DateTime(2026, 2, 15), now),
            Create(food.Id, 410.75m, TransactionType.Expense, "Market alışverişi", new DateTime(2026, 2, 8), now),
            Create(rent.Id, 1200m, TransactionType.Expense, "Daire kirası", new DateTime(2026, 2, 3), now),
            Create(entertainment.Id, 150m, TransactionType.Expense, "Sinema ve yemek", new DateTime(2026, 2, 20), now),

            // Mart 2026
            Create(salary.Id, 4500m, TransactionType.Income, "Mart maaşı", new DateTime(2026, 3, 1), now),
            Create(food.Id, 290m, TransactionType.Expense, "Market alışverişi", new DateTime(2026, 3, 6), now),
            Create(rent.Id, 1200m, TransactionType.Expense, "Daire kirası", new DateTime(2026, 3, 3), now),
            Create(transport.Id, 95.25m, TransactionType.Expense, "Yakıt", new DateTime(2026, 3, 12), now),
            Create(entertainment.Id, 75m, TransactionType.Expense, "Yayın aboneliği", new DateTime(2026, 3, 18), now),

            // Nisan 2026
            Create(salary.Id, 4700m, TransactionType.Income, "Nisan maaşı + prim", new DateTime(2026, 4, 1), now),
            Create(freelance.Id, 1200m, TransactionType.Income, "Danışmanlık", new DateTime(2026, 4, 22), now),
            Create(food.Id, 355.40m, TransactionType.Expense, "Market alışverişi", new DateTime(2026, 4, 9), now),
            Create(rent.Id, 1200m, TransactionType.Expense, "Daire kirası", new DateTime(2026, 4, 3), now),
            Create(transport.Id, 60m, TransactionType.Expense, "Otobüs kartı", new DateTime(2026, 4, 14), now)
        };

        context.Transactions.AddRange(transactions);
        await context.SaveChangesAsync();
    }

    private static Transaction Create(
        int categoryId,
        decimal amount,
        TransactionType type,
        string note,
        DateTime occurredAt,
        DateTime createdAt) =>
        new()
        {
            CategoryId = categoryId,
            Amount = amount,
            Type = type,
            Note = note,
            OccurredAt = DateTime.SpecifyKind(occurredAt, DateTimeKind.Utc),
            CreatedAt = createdAt
        };
}
