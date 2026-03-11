using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;
using System.Collections.ObjectModel;

namespace Contable.Desktop.ViewModels;

public partial class LedgerViewModel : ObservableObject
{
    private readonly IJournalEntryService _entryService;
    private readonly IAccountService _accountService;

    [ObservableProperty]
    private Account? selectedAccount;

    [ObservableProperty]
    private ObservableCollection<Account> availableAccounts = new();

    [ObservableProperty]
    private ObservableCollection<LedgerLineItem> ledgerLines = new();

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private decimal currentBalance;

    public LedgerViewModel(IJournalEntryService entryService, IAccountService accountService)
    {
        _entryService = entryService;
        _accountService = accountService;
    }

    [RelayCommand]
    private async Task LoadAccountsAsync()
    {
        try
        {
            var accounts = await _accountService.GetAllAccountsAsync();
            AvailableAccounts.Clear();
            foreach (var account in accounts)
            {
                AvailableAccounts.Add(account);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error loading accounts: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task LoadLedgerAsync()
    {
        try
        {
            if (SelectedAccount == null)
            {
                StatusMessage = "Please select an account";
                return;
            }

            var lines = await _entryService.GetAccountLedgerAsync(SelectedAccount.Id);
            LedgerLines.Clear();

            decimal runningBalance = 0;
            foreach (var line in lines)
            {
                var normalSide = SelectedAccount.GetNormalBalanceSide();
                var amount = line.Amount;

                if (line.Side == normalSide)
                    runningBalance += amount;
                else
                    runningBalance -= amount;

                LedgerLines.Add(new LedgerLineItem
                {
                    Date = line.JournalEntry.Date.ToShortDateString(),
                    Description = line.JournalEntry.Description,
                    DebitAmount = line.Side == EntrySide.Debit ? amount.ToString("N2") : string.Empty,
                    CreditAmount = line.Side == EntrySide.Credit ? amount.ToString("N2") : string.Empty,
                    RunningBalance = runningBalance.ToString("N2")
                });
            }

            CurrentBalance = runningBalance;
            StatusMessage = $"Loaded {LedgerLines.Count} transactions";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }
}

public class LedgerLineItem
{
    public string Date { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DebitAmount { get; set; } = string.Empty;
    public string CreditAmount { get; set; } = string.Empty;
    public string RunningBalance { get; set; } = string.Empty;
}
