namespace Contable.Domain.Entities;

public class JournalEntry
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public ICollection<EntryLine> Lines { get; set; } = new List<EntryLine>();

    public bool IsBalanced()
    {
        if (!Lines.Any())
            return false;

        var totalDebit = Lines
            .Where(l => l.Side == Enums.EntrySide.Debit)
            .Sum(l => l.Amount);

        var totalCredit = Lines
            .Where(l => l.Side == Enums.EntrySide.Credit)
            .Sum(l => l.Amount);

        return totalDebit == totalCredit && totalDebit > 0;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Description))
            throw new InvalidOperationException("Description is required");

        if (Date > DateTime.Today)
            throw new InvalidOperationException("Date cannot be in the future");

        if (Lines.Count < 2)
            throw new InvalidOperationException("At least 2 lines required (one debit, one credit)");

        if (!IsBalanced())
            throw new InvalidOperationException("Entry is not balanced - sum of debits must equal sum of credits");
    }
}
