# Quick Start Guide

## Running the Application

### Option 1: Using Visual Studio
1. Open `src/Contable.sln` in Visual Studio 2022 or later
2. Set `Contable.Desktop` as the startup project
3. Press F5 to run

### Option 2: Using Command Line
```bash
cd src
dotnet run --project Contable.Desktop/Contable.Desktop.csproj
```

## First Steps

### 1. Create Accounts

Navigate to the "Accounts" tab and create some basic accounts:

**Asset Accounts:**
- Code: 1000, Name: Cash, Type: Asset
- Code: 1100, Name: Bank Account, Type: Asset

**Expense Accounts:**
- Code: 5000, Name: Food, Type: Expense
- Code: 5100, Name: Utilities, Type: Expense

**Income Accounts:**
- Code: 4000, Name: Salary, Type: Income

### 2. Create a Journal Entry

Navigate to the "Journal Entries" tab:

1. Set the date (default is today)
2. Enter a description (e.g., "Initial deposit")
3. Click "Add Line" to create entry lines
4. Select account, side (Debit/Credit), and amount for each line
5. Ensure Total Debit = Total Credit (green "Balanced" indicator will show)
6. Click "Save Entry"

**Example Transaction:**
```
Date: 2026-03-11
Description: Received salary and deposited to bank

Lines:
- Bank Account | Debit  | $3000.00
- Salary       | Credit | $3000.00

Status: ✓ Balanced
```

### 3. View Account Ledger

Navigate to the "Ledger" tab:

1. Select an account from the dropdown
2. Click "Load Ledger"
3. View all transactions affecting that account
4. See the running balance after each transaction

## Common Workflows

### Recording a Purchase

```
Description: Bought groceries

Lines:
- Food        | Debit  | $150.00
- Cash        | Credit | $150.00
```

### Recording Income

```
Description: Monthly salary

Lines:
- Bank Account | Debit  | $3500.00
- Salary       | Credit | $3500.00
```

### Multiple Lines Transaction

```
Description: Paid bills

Lines:
- Utilities    | Debit  | $80.00
- Food         | Debit  | $120.00
- Bank Account | Credit | $200.00
```

## Tips

- Always ensure entries are balanced before saving
- Use clear, descriptive names for accounts
- Keep descriptions concise but informative
- Review the ledger regularly to track account balances
- Account codes help organize accounts by category (1xxx = Assets, 4xxx = Income, 5xxx = Expenses, etc.)

## Database Location

The database file is automatically created at:
```
%LOCALAPPDATA%\Contable\contable.db
```

You can back up this file to preserve your accounting data.

## Troubleshooting

### Application won't start
- Verify .NET 9 SDK is installed: `dotnet --version`
- Check that all projects build successfully: `dotnet build`

### Database errors
- Check that %LOCALAPPDATA%\Contable directory exists and is writable
- Delete the database file to start fresh (all data will be lost)

### Unbalanced entries
- Double-check that sum of debits equals sum of credits
- Ensure all amounts are positive numbers
- Verify at least 2 lines exist (minimum one debit, one credit)
