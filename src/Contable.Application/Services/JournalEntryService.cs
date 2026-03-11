using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;

namespace Contable.Application.Services;

public class JournalEntryService : IJournalEntryService
{
    private readonly IJournalEntryRepository _repository;
    private readonly IAccountRepository _accountRepository;

    public JournalEntryService(IJournalEntryRepository repository, IAccountRepository accountRepository)
    {
        _repository = repository;
        _accountRepository = accountRepository;
    }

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
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null)
                throw new InvalidOperationException($"Account with ID {accountId} not found");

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
        return await _repository.AddAsync(entry);
    }

    public async Task<IEnumerable<JournalEntry>> GetAllEntriesAsync(DateTime? from = null, DateTime? to = null)
    {
        return await _repository.GetAllAsync(from, to);
    }

    public async Task<JournalEntry?> GetEntryByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<EntryLine>> GetAccountLedgerAsync(int accountId)
    {
        return await _repository.GetAccountLedgerAsync(accountId);
    }
}
