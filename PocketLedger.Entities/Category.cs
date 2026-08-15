using PocketLedger.Entities.Enums;

namespace PocketLedger.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public string? Color { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
