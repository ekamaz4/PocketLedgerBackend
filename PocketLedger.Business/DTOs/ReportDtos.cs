using PocketLedger.Entities.Enums;

namespace PocketLedger.Business.DTOs;

public class MonthlyReportDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Net { get; set; }
}

public class CategoryReportDto
{
    public string CategoryName { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public decimal TotalAmount { get; set; }
    public int TransactionCount { get; set; }
}
