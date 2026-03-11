using Contable.Domain.Entities;

namespace Contable.Application.Interfaces;

public interface IJournalEntryRepository
{
    Task<JournalEntry?> GetByIdAsync(int id);
    Task<IEnumerable<JournalEntry>> GetAllAsync(DateTime? from = null, DateTime? to = null);
    Task<IEnumerable<EntryLine>> GetAccountLedgerAsync(int accountId);
    Task<JournalEntry> AddAsync(JournalEntry entry);
    Task UpdateAsync(JournalEntry entry);
    Task DeleteAsync(int id);
}
