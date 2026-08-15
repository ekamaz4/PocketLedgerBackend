using PocketLedger.Entities;
using PocketLedger.Entities.Enums;

namespace PocketLedger.Data.Repositories;

public interface ITransactionRepository
{
    Task<IReadOnlyList<Transaction>> GetFilteredAsync(
        DateTime? from,
        DateTime? to,
        int? categoryId,
        TransactionType? type,
        CancellationToken cancellationToken = default);

    Task<Transaction?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Transaction> AddAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task UpdateAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task DeleteAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> GetByDateRangeAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> GetByYearAsync(int year, CancellationToken cancellationToken = default);
}
