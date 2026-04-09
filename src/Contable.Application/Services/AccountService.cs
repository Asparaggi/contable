using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;

namespace Contable.Application.Services;

public class AccountService(IAccountRepository repository) : IAccountService
{
    public async Task<Account> CreateAccountAsync(string code, string name, AccountType type)
    {
        var account = new Account
        {
            Code = code,
            Name = name,
            Type = type,
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        return await repository.AddAsync(account);
    }

    public async Task<IEnumerable<Account>> GetAllAccountsAsync(bool includeInactive = false)
    {
        return await repository.GetAllAsync(includeInactive);
    }

    public async Task<Account?> GetAccountByIdAsync(int id)
    {
        return await repository.GetByIdAsync(id);
    }

    public async Task<Account?> GetAccountByCodeAsync(string code)
    {
        return await repository.GetByCodeAsync(code);
    }

    public async Task UpdateAccountAsync(Account account)
    {
        await repository.UpdateAsync(account);
    }

    public async Task<bool> DeactivateAccountAsync(int id)
    {
        return await repository.DeactivateAsync(id);
    }
}
