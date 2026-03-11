using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;
using Contable.Domain.Exceptions;
using System.Collections.ObjectModel;

namespace Contable.Desktop.ViewModels;

public partial class AccountViewModel : ObservableObject
{
    private readonly IAccountService _accountService;

    [ObservableProperty]
    private string code = string.Empty;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private AccountType selectedType = AccountType.Asset;

    [ObservableProperty]
    private ObservableCollection<Account> accounts = new();

    [ObservableProperty]
    private string statusMessage = string.Empty;

    public Array AccountTypes => Enum.GetValues(typeof(AccountType));

    public AccountViewModel(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [RelayCommand]
    private async Task LoadAccountsAsync()
    {
        try
        {
            var accountList = await _accountService.GetAllAccountsAsync();
            Accounts.Clear();
            foreach (var account in accountList)
            {
                Accounts.Add(account);
            }
            StatusMessage = $"Loaded {Accounts.Count} accounts";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error loading accounts: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task CreateAccountAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Code) || string.IsNullOrWhiteSpace(Name))
            {
                StatusMessage = "Code and Name are required";
                return;
            }

            var account = await _accountService.CreateAccountAsync(Code, Name, SelectedType);
            Accounts.Add(account);
            
            Code = string.Empty;
            Name = string.Empty;
            StatusMessage = $"Account {account.Code} created successfully";
        }
        catch (DuplicateAccountCodeException ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }
}
