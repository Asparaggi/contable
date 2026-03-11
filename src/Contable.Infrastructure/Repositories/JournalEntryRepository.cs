using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contable.Infrastructure.Repositories;

public class JournalEntryRepository : IJournalEntryRepository
{
    private readonly ContableDbContext _context;

    public JournalEntryRepository(ContableDbContext context)
    {
        _context = context;
    }

    public async Task<JournalEntry?> GetByIdAsync(int id)
    {
        return await _context.JournalEntries
            .Include(e => e.Lines)
            .ThenInclude(l => l.Account)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<JournalEntry>> GetAllAsync(DateTime? from = null, DateTime? to = null)
    {
        var query = _context.JournalEntries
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
        return await _context.EntryLines
            .Include(l => l.JournalEntry)
            .Include(l => l.Account)
            .Where(l => l.AccountId == accountId)
            .OrderBy(l => l.JournalEntry.Date)
            .ToListAsync();
    }

    public async Task<JournalEntry> AddAsync(JournalEntry entry)
    {
        entry.Validate();
        _context.JournalEntries.Add(entry);
        await _context.SaveChangesAsync();
        return entry;
    }

    public async Task UpdateAsync(JournalEntry entry)
    {
        entry.Validate();
        _context.JournalEntries.Update(entry);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entry = await GetByIdAsync(id);
        if (entry != null)
        {
            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();
        }
    }
}
