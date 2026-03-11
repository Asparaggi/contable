using Contable.Domain.Entities;

namespace Contable.Application.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(int id);
    Task<Account?> GetByCodeAsync(string code);
    Task<IEnumerable<Account>> GetAllAsync(bool includeInactive = false);
    Task<Account> AddAsync(Account account);
    Task UpdateAsync(Account account);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(string code);
}
