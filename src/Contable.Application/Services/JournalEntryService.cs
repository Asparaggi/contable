using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;

namespace Contable.Application.Services;

public class JournalEntryService(
    IJournalEntryRepository repository,
    IAccountRepository accountRepository) : IJournalEntryService
{
    public async Task<JournalEntry> CreateEntryAsync(DateTime date, string description, List<(int AccountId, EntrySide Side, decimal Amount, string? Note)> lines)
    {
        var entry = new JournalEntry
        {
            Date = date,
            Description = description,
            CreatedDate = DateTime.Now
        };

        foreach (var (accountId, side, amount, note) in lines)
        {
            var account = await accountRepository.GetByIdAsync(accountId) 
                ?? throw new InvalidOperationException($"Account with ID {accountId} not found");

            if (!account.IsActive)
                throw new InvalidOperationException($"Account {account.Code} is not active");

            var line = new EntryLine
            {
                AccountId = accountId,
                Side = side,
                Amount = amount,
                Note = note
            };

            line.Validate();
            entry.Lines.Add(line);
        }

        entry.Validate();
        return await repository.AddAsync(entry);
    }

    public async Task<IEnumerable<JournalEntry>> GetAllEntriesAsync(DateTime? from = null, DateTime? to = null)
    {
        return await repository.GetAllAsync(from, to);
    }

    public async Task<JournalEntry?> GetEntryByIdAsync(int id)
    {
        return await repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<EntryLine>> GetAccountLedgerAsync(int accountId)
    {
        return await repository.GetAccountLedgerAsync(accountId);
    }
}
