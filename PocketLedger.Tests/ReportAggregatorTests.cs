using FluentAssertions;
using Moq;
using PocketLedger.Business.Services;
using PocketLedger.Data.Repositories;
using PocketLedger.Entities;
using PocketLedger.Entities.Enums;

namespace PocketLedger.Tests;

public class ReportAggregatorTests
{
    [Fact]
    public void AggregateMonthly_CalculatesIncomeExpenseAndNetPerMonth()
    {
        var transactions = new List<Transaction>
        {
            Tx(TransactionType.Income, 5000m, new DateTime(2026, 1, 1)),
            Tx(TransactionType.Expense, 1200m, new DateTime(2026, 1, 5)),
            Tx(TransactionType.Expense, 300m, new DateTime(2026, 1, 10)),
            Tx(TransactionType.Income, 4500m, new DateTime(2026, 2, 1)),
            Tx(TransactionType.Expense, 800m, new DateTime(2026, 2, 8)),
            Tx(TransactionType.Income, 1000m, new DateTime(2025, 12, 1)) // different year — ignored
        };

        var result = ReportAggregator.AggregateMonthly(transactions, 2026);

        result.Should().HaveCount(2);

        var january = result.Single(r => r.Month == 1);
        january.MonthName.Should().Be("Ocak");
        january.TotalIncome.Should().Be(5000m);
        january.TotalExpense.Should().Be(1500m);
        january.Net.Should().Be(3500m);

        var february = result.Single(r => r.Month == 2);
        february.TotalIncome.Should().Be(4500m);
        february.TotalExpense.Should().Be(800m);
        february.Net.Should().Be(3700m);
    }

    [Fact]
    public void AggregateByCategory_GroupsTotalsAndCounts()
    {
        var food = new Category { Id = 1, Name = "Yiyecek", Type = TransactionType.Expense };
        var salary = new Category { Id = 2, Name = "Maaş", Type = TransactionType.Income };

        var transactions = new List<Transaction>
        {
            Tx(TransactionType.Expense, 50m, new DateTime(2026, 3, 1), food),
            Tx(TransactionType.Expense, 75m, new DateTime(2026, 3, 2), food),
            Tx(TransactionType.Income, 4000m, new DateTime(2026, 3, 1), salary)
        };

        var result = ReportAggregator.AggregateByCategory(transactions);

        result.Should().HaveCount(2);

        var salaryReport = result.Single(r => r.CategoryName == "Maaş");
        salaryReport.Type.Should().Be(TransactionType.Income);
        salaryReport.TotalAmount.Should().Be(4000m);
        salaryReport.TransactionCount.Should().Be(1);

        var foodReport = result.Single(r => r.CategoryName == "Yiyecek");
        foodReport.Type.Should().Be(TransactionType.Expense);
        foodReport.TotalAmount.Should().Be(125m);
        foodReport.TransactionCount.Should().Be(2);

        result.First().CategoryName.Should().Be("Maaş"); // ordered by TotalAmount desc
    }

    [Fact]
    public async Task ReportService_GetMonthlyReport_UsesRepositoryData()
    {
        var transactions = new List<Transaction>
        {
            Tx(TransactionType.Income, 2000m, new DateTime(2026, 4, 1)),
            Tx(TransactionType.Expense, 500m, new DateTime(2026, 4, 15))
        };

        var mock = new Mock<ITransactionRepository>();
        mock.Setup(r => r.GetByYearAsync(2026, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        var service = new ReportService(mock.Object);
        var result = await service.GetMonthlyReportAsync(2026);

        result.Should().ContainSingle();
        result[0].Month.Should().Be(4);
        result[0].TotalIncome.Should().Be(2000m);
        result[0].TotalExpense.Should().Be(500m);
        result[0].Net.Should().Be(1500m);

        mock.Verify(r => r.GetByYearAsync(2026, It.IsAny<CancellationToken>()), Times.Once);
    }

    private static Transaction Tx(
        TransactionType type,
        decimal amount,
        DateTime occurredAt,
        Category? category = null)
    {
        category ??= new Category
        {
            Id = 1,
            Name = "Default",
            Type = type
        };

        return new Transaction
        {
            CategoryId = category.Id,
            Category = category,
            Amount = amount,
            Type = type,
            OccurredAt = occurredAt,
            CreatedAt = DateTime.UtcNow
        };
    }
}
