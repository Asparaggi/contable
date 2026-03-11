using Contable.Domain.Entities;
using Contable.Domain.Enums;

namespace Contable.Application.Interfaces;

public interface IAccountService
{
    Task<Account> CreateAccountAsync(string code, string name, AccountType type);
    Task<IEnumerable<Account>> GetAllAccountsAsync(bool includeInactive = false);
    Task<Account?> GetAccountByIdAsync(int id);
    Task<Account?> GetAccountByCodeAsync(string code);
    Task UpdateAccountAsync(Account account);
    Task DeactivateAccountAsync(int id);
}
