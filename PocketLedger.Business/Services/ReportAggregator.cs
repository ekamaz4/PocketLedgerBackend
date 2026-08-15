using System.Globalization;
using PocketLedger.Business.DTOs;
using PocketLedger.Entities;
using PocketLedger.Entities.Enums;

namespace PocketLedger.Business.Services;

/// <summary>
/// Pure LINQ aggregation helpers — easy to unit test without a database.
/// </summary>
public static class ReportAggregator
{
    public static IReadOnlyList<MonthlyReportDto> AggregateMonthly(IEnumerable<Transaction> transactions, int year)
    {
        return transactions
            .Where(t => t.OccurredAt.Year == year)
            .GroupBy(t => t.OccurredAt.Month)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var totalIncome = g.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
                var totalExpense = g.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

                return new MonthlyReportDto
                {
                    Year = year,
                    Month = g.Key,
                    MonthName = CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetMonthName(g.Key),
                    TotalIncome = totalIncome,
                    TotalExpense = totalExpense,
                    Net = totalIncome - totalExpense
                };
            })
            .ToList();
    }

    public static IReadOnlyList<CategoryReportDto> AggregateByCategory(IEnumerable<Transaction> transactions)
    {
        return transactions
            .GroupBy(t => new { t.CategoryId, CategoryName = t.Category.Name, t.Type })
            .OrderByDescending(g => g.Sum(t => t.Amount))
            .Select(g => new CategoryReportDto
            {
                CategoryName = g.Key.CategoryName,
                Type = g.Key.Type,
                TotalAmount = g.Sum(t => t.Amount),
                TransactionCount = g.Count()
            })
            .ToList();
    }
}
