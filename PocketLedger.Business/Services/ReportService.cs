using PocketLedger.Business.DTOs;
using PocketLedger.Data.Repositories;

namespace PocketLedger.Business.Services;

public interface IReportService
{
    Task<IReadOnlyList<MonthlyReportDto>> GetMonthlyReportAsync(int year, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoryReportDto>> GetByCategoryReportAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default);
}

public class ReportService : IReportService
{
    private readonly ITransactionRepository _transactionRepository;

    public ReportService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<IReadOnlyList<MonthlyReportDto>> GetMonthlyReportAsync(
        int year,
        CancellationToken cancellationToken = default)
    {
        var transactions = await _transactionRepository.GetByYearAsync(year, cancellationToken);
        return ReportAggregator.AggregateMonthly(transactions, year);
    }

    public async Task<IReadOnlyList<CategoryReportDto>> GetByCategoryReportAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var transactions = await _transactionRepository.GetByDateRangeAsync(from, to, cancellationToken);
        return ReportAggregator.AggregateByCategory(transactions);
    }
}
