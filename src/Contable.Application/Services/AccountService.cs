using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;

namespace Contable.Application.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _repository;

    public AccountService(IAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<Account> CreateAccountAsync(string code, string name, AccountType type)
    {
        if (await _repository.ExistsAsync(code))
            throw new InvalidOperationException($"Account with code {code} already exists");

        var account = new Account
        {
            Code = code,
            Name = name,
            Type = type,
            IsActive = true,
            CreatedDate = DateTime.Now
        };

        return await _repository.AddAsync(account);
    }

    public async Task<IEnumerable<Account>> GetAllAccountsAsync(bool includeInactive = false)
    {
        return await _repository.GetAllAsync(includeInactive);
    }

    public async Task<Account?> GetAccountByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Account?> GetAccountByCodeAsync(string code)
    {
        return await _repository.GetByCodeAsync(code);
    }

    public async Task UpdateAccountAsync(Account account)
    {
        await _repository.UpdateAsync(account);
    }

    public async Task DeactivateAccountAsync(int id)
    {
        var account = await _repository.GetByIdAsync(id);
        if (account != null)
        {
            account.IsActive = false;
            await _repository.UpdateAsync(account);
        }
    }
}
