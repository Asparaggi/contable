using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Exceptions;
using Contable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contable.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ContableDbContext _context;

    public AccountRepository(ContableDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByIdAsync(int id)
    {
        return await _context.Accounts
            .Include(a => a.EntryLines)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Account?> GetByCodeAsync(string code)
    {
        return await _context.Accounts
            .FirstOrDefaultAsync(a => a.Code == code);
    }

    public async Task<IEnumerable<Account>> GetAllAsync(bool includeInactive = false)
    {
        var query = _context.Accounts.AsQueryable();

        if (!includeInactive)
            query = query.Where(a => a.IsActive);

        return await query.OrderBy(a => a.Code).ToListAsync();
    }

    public async Task<Account> AddAsync(Account account)
    {
        _context.Accounts.Add(account);
        
        try
        {
            await _context.SaveChangesAsync();
            return account;
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new DuplicateAccountCodeException(account.Code);
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        return ex.InnerException?.Message.Contains("UNIQUE constraint failed", StringComparison.OrdinalIgnoreCase) ?? false;
    }

    public async Task UpdateAsync(Account account)
    {
        _context.Accounts.Update(account);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var account = await GetByIdAsync(id);
        if (account != null)
        {
            if (account.EntryLines.Any())
                throw new InvalidOperationException("Cannot delete account with existing entries");

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var rowsAffected = await _context.Accounts
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsActive, false));

        return rowsAffected > 0;
    }
}
