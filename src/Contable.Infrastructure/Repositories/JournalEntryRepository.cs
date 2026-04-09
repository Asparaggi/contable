using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contable.Infrastructure.Repositories;

public class JournalEntryRepository(ContableDbContext context) : IJournalEntryRepository
{
    public async Task<JournalEntry?> GetByIdAsync(int id)
    {
        return await context.JournalEntries
            .Include(e => e.Lines)
            .ThenInclude(l => l.Account)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<JournalEntry>> GetAllAsync(DateTime? from = null, DateTime? to = null)
    {
        var query = context.JournalEntries
            .Include(e => e.Lines)
            .ThenInclude(l => l.Account)
            .AsQueryable();

        if (from.HasValue)
            query = query.Where(e => e.Date >= from.Value);

        if (to.HasValue)
            query = query.Where(e => e.Date <= to.Value);

        return await query.OrderBy(e => e.Date).ToListAsync();
    }

    public async Task<IEnumerable<EntryLine>> GetAccountLedgerAsync(int accountId)
    {
        return await context.EntryLines
            .Include(l => l.JournalEntry)
            .Include(l => l.Account)
            .Where(l => l.AccountId == accountId)
            .OrderBy(l => l.JournalEntry.Date)
            .ToListAsync();
    }

    public async Task<JournalEntry> AddAsync(JournalEntry entry)
    {
        entry.Validate();
        context.JournalEntries.Add(entry);
        await context.SaveChangesAsync();
        return entry;
    }

    public async Task UpdateAsync(JournalEntry entry)
    {
        entry.Validate();
        context.JournalEntries.Update(entry);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entry = await GetByIdAsync(id);
        if (entry != null)
        {
            context.JournalEntries.Remove(entry);
            await context.SaveChangesAsync();
        }
    }
}
