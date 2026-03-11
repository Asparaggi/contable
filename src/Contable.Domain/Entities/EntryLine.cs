using Contable.Domain.Enums;

namespace Contable.Domain.Entities;

public class EntryLine
{
    public int Id { get; set; }
    public int JournalEntryId { get; set; }
    public int AccountId { get; set; }
    public EntrySide Side { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }

    public JournalEntry JournalEntry { get; set; } = null!;
    public Account Account { get; set; } = null!;

    public void Validate()
    {
        if (Amount <= 0)
            throw new InvalidOperationException("Amount must be greater than zero");

        if (AccountId <= 0)
            throw new InvalidOperationException("Valid account reference required");
    }
}
