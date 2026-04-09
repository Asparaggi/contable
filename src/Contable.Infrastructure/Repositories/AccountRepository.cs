using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Exceptions;
using Contable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contable.Infrastructure.Repositories;

public class AccountRepository(ContableDbContext context) : IAccountRepository
{
    public async Task<Account?> GetByIdAsync(int id)
    {
        return await context.Accounts
            .Include(a => a.EntryLines)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Account?> GetByCodeAsync(string code)
    {
        return await context.Accounts
            .FirstOrDefaultAsync(a => a.Code == code);
    }

    public async Task<IEnumerable<Account>> GetAllAsync(bool includeInactive = false)
    {
        var query = context.Accounts.AsQueryable();

        if (!includeInactive)
            query = query.Where(a => a.IsActive);

        return await query.OrderBy(a => a.Code).ToListAsync();
    }

    public async Task<Account> AddAsync(Account account)
    {
        context.Accounts.Add(account);
        
        try
        {
            await context.SaveChangesAsync();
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
        context.Accounts.Update(account);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var account = await GetByIdAsync(id);
        if (account != null)
        {
            if (account.EntryLines.Any())
                throw new InvalidOperationException("Cannot delete account with existing entries");

            context.Accounts.Remove(account);
            await context.SaveChangesAsync();
        }
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var rowsAffected = await context.Accounts
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsActive, false));

        return rowsAffected > 0;
    }
}
