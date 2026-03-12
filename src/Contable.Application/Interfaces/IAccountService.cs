using Contable.Domain.Entities;
using Contable.Domain.Enums;
using Contable.Domain.Exceptions;

namespace Contable.Application.Interfaces;

public interface IAccountService
{
    /// <exception cref="DuplicateAccountCodeException">Thrown when account code already exists</exception>
    Task<Account> CreateAccountAsync(string code, string name, AccountType type);
    Task<IEnumerable<Account>> GetAllAccountsAsync(bool includeInactive = false);
    Task<Account?> GetAccountByIdAsync(int id);
    Task<Account?> GetAccountByCodeAsync(string code);
    Task UpdateAccountAsync(Account account);
    /// <returns>True if account was deactivated, false if not found</returns>
    Task<bool> DeactivateAccountAsync(int id);
}
