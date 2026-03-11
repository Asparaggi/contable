using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;
using System.Collections.ObjectModel;

namespace Contable.Desktop.ViewModels;

public partial class JournalEntryViewModel : ObservableObject
{
    private readonly IJournalEntryService _entryService;
    private readonly IAccountService _accountService;

    [ObservableProperty]
    private DateTime entryDate = DateTime.Today;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private ObservableCollection<EntryLineItem> lines = new();

    [ObservableProperty]
    private ObservableCollection<Account> availableAccounts = new();

    [ObservableProperty]
    private ObservableCollection<JournalEntry> entries = new();

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private decimal totalDebit;

    [ObservableProperty]
    private decimal totalCredit;

    [ObservableProperty]
    private bool isBalanced;

    public JournalEntryViewModel(IJournalEntryService entryService, IAccountService accountService)
    {
        _entryService = entryService;
        _accountService = accountService;
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            var accounts = await _accountService.GetAllAccountsAsync();
            AvailableAccounts.Clear();
            foreach (var account in accounts)
            {
                AvailableAccounts.Add(account);
            }

            var journalEntries = await _entryService.GetAllEntriesAsync();
            Entries.Clear();
            foreach (var entry in journalEntries)
            {
                Entries.Add(entry);
            }

            StatusMessage = "Data loaded successfully";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error loading data: {ex.Message}";
        }
    }

    [RelayCommand]
    private void AddLine()
    {
        if (AvailableAccounts.Count == 0)
        {
            StatusMessage = "No accounts available. Create accounts first.";
            return;
        }

        Lines.Add(new EntryLineItem
        {
            Account = AvailableAccounts[0],
            Side = EntrySide.Debit,
            Amount = 0
        });
        RecalculateTotals();
    }

    [RelayCommand]
    private void RemoveLine(EntryLineItem line)
    {
        Lines.Remove(line);
        RecalculateTotals();
    }

    [RelayCommand]
    private async Task SaveEntryAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Description))
            {
                StatusMessage = "Description is required";
                return;
            }

            if (Lines.Count < 2)
            {
                StatusMessage = "At least 2 lines required";
                return;
            }

            if (!IsBalanced)
            {
                StatusMessage = "Entry is not balanced";
                return;
            }

            var linesList = Lines.Select(l => (
                l.Account.Id,
                l.Side,
                l.Amount,
                l.Note
            )).ToList();

            var entry = await _entryService.CreateEntryAsync(EntryDate, Description, linesList);
            Entries.Insert(0, entry);

            Description = string.Empty;
            Lines.Clear();
            AddLine();
            StatusMessage = "Entry saved successfully";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }

    private void RecalculateTotals()
    {
        TotalDebit = Lines.Where(l => l.Side == EntrySide.Debit).Sum(l => l.Amount);
        TotalCredit = Lines.Where(l => l.Side == EntrySide.Credit).Sum(l => l.Amount);
        IsBalanced = TotalDebit == TotalCredit && TotalDebit > 0;
    }

    partial void OnLinesChanged(ObservableCollection<EntryLineItem> value)
    {
        foreach (var line in value)
        {
            line.PropertyChanged += (s, e) => RecalculateTotals();
        }
    }
}

public partial class EntryLineItem : ObservableObject
{
    [ObservableProperty]
    private Account account = null!;

    [ObservableProperty]
    private EntrySide side;

    [ObservableProperty]
    private decimal amount;

    [ObservableProperty]
    private string? note;
}
