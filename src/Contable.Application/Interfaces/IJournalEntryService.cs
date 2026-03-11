using Contable.Domain.Entities;
using Contable.Domain.Enums;

namespace Contable.Application.Interfaces;

public interface IJournalEntryService
{
    Task<JournalEntry> CreateEntryAsync(DateTime date, string description, List<(int AccountId, EntrySide Side, decimal Amount, string? Note)> lines);
    Task<IEnumerable<JournalEntry>> GetAllEntriesAsync(DateTime? from = null, DateTime? to = null);
    Task<JournalEntry?> GetEntryByIdAsync(int id);
    Task<IEnumerable<EntryLine>> GetAccountLedgerAsync(int accountId);
}
