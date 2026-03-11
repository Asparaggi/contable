using Contable.Domain.Enums;

namespace Contable.Domain.Entities;

public class Account
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public ICollection<EntryLine> EntryLines { get; set; } = new List<EntryLine>();

    public EntrySide GetNormalBalanceSide()
    {
        return Type switch
        {
            AccountType.Asset => EntrySide.Debit,
            AccountType.Expense => EntrySide.Debit,
            AccountType.Liability => EntrySide.Credit,
            AccountType.Equity => EntrySide.Credit,
            AccountType.Income => EntrySide.Credit,
            _ => throw new InvalidOperationException($"Unknown account type: {Type}")
        };
    }

    public decimal CalculateBalance()
    {
        var totalDebit = EntryLines
            .Where(l => l.Side == EntrySide.Debit)
            .Sum(l => l.Amount);

        var totalCredit = EntryLines
            .Where(l => l.Side == EntrySide.Credit)
            .Sum(l => l.Amount);

        return GetNormalBalanceSide() == EntrySide.Debit
            ? totalDebit - totalCredit
            : totalCredit - totalDebit;
    }
}
