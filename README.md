# Home Accounting System

Modern Windows desktop application for home accounting, built to replace a legacy GW-BASIC application.

## Tech Stack

- **Language**: C# (.NET 9)
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Database**: SQLite with Entity Framework Core 9
- **Architecture**: Clean Architecture with MVVM pattern
- **Dependencies**:
  - CommunityToolkit.Mvvm for MVVM implementation
  - Microsoft.Extensions.DependencyInjection for DI
  - Microsoft.EntityFrameworkCore.Sqlite for data access

## Project Structure

```
src/
├── Contable.Domain/          # Core business entities and rules
│   ├── Entities/             # Account, JournalEntry, EntryLine
│   └── Enums/                # AccountType, EntrySide
├── Contable.Application/     # Business logic and use cases
│   ├── Interfaces/           # Repository contracts
│   └── Services/             # Business services
├── Contable.Infrastructure/  # Data access implementation
│   ├── Data/                 # DbContext
│   └── Repositories/         # Repository implementations
└── Contable.Desktop/         # WPF UI layer
    ├── ViewModels/           # MVVM ViewModels
    └── Views/                # XAML views (UserControls)
```

## Features

### 1. Account Management
- Create and manage accounting accounts
- Support for 5 account types: Asset, Liability, Equity, Income, Expense
- Unique account codes
- Active/inactive status

### 2. Journal Entries
- Create double-entry accounting transactions
- Automatic balance validation (Debit = Credit)
- Support for multiple lines per entry
- Date and description tracking

### 3. Account Ledger
- View all transactions for a specific account
- Running balance calculation
- Chronological order display
- Separate debit/credit columns

## Getting Started

### Prerequisites

- Windows 10/11
- .NET 9 SDK

### Build and Run

```bash
cd src
dotnet build
dotnet run --project Contable.Desktop/Contable.Desktop.csproj
```

### Database Location

The SQLite database is stored at:
```
%LOCALAPPDATA%\Contable\contable.db
```

## Accounting Concepts

### Double-Entry Bookkeeping (Partida Doble)
Every transaction must be balanced:
- Sum of all debits = Sum of all credits
- This ensures accounting integrity

### Account Types and Normal Balances

| Account Type | Normal Balance Side |
|--------------|-------------------|
| Asset        | Debit             |
| Expense      | Debit             |
| Liability    | Credit            |
| Equity       | Credit            |
| Income       | Credit            |

### Balance Calculation

**For debit-normal accounts (Asset, Expense):**
```
Balance = Total Debits - Total Credits
```

**For credit-normal accounts (Liability, Equity, Income):**
```
Balance = Total Credits - Total Debits
```

## Development

### Code Style

This project follows these conventions:
- Comments must be in English
- Avoid unnecessary comments - code should be self-documenting
- Only comment non-obvious intent or business rules
- Use meaningful variable and method names

### Architecture Principles

- **Separation of Concerns**: Each layer has a single responsibility
- **Dependency Inversion**: Business logic depends on interfaces, not implementations
- **MVVM Pattern**: Clear separation between UI and business logic
- **Repository Pattern**: Abstraction over data access

## Future Enhancements

- Reports generation (Balance Sheet, Income Statement)
- Period closing functionality
- Data export (CSV, PDF)
- Multi-currency support
- Budget tracking
- Search and filtering capabilities
- Data backup and restore

## License

Personal project for home use.
