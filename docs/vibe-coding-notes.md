# Vibe Coding Notes for Cursor

This document provides guidance for continuing development with Cursor's vibe coding capabilities.

## Project Setup

The project is configured with a Cursor SKILL located at:
```
.cursor/skills/comment-policy/SKILL.md
```

This skill ensures:
- All code comments are in English
- Unnecessary comments are avoided
- Only non-obvious intent is commented

## Architecture Overview

```
┌─────────────────────────────────────────┐
│          Contable.Desktop (WPF)         │
│         ViewModels + Views              │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│      Contable.Application               │
│      Services + Interfaces              │
└────────────────┬────────────────────────┘
                 │
         ┌───────┴────────┐
         │                │
┌────────▼──────┐  ┌──────▼────────────────┐
│Contable.Domain│  │Contable.Infrastructure│
│Entities+Enums │  │  Repositories + EF    │
└───────────────┘  └───────────────────────┘
```

## Key Files for Vibe Coding

### Domain Layer (Business Rules)
- `src/Contable.Domain/Entities/Account.cs` - Account entity with balance calculation
- `src/Contable.Domain/Entities/JournalEntry.cs` - Journal entry with validation
- `src/Contable.Domain/Entities/EntryLine.cs` - Individual debit/credit line
- `src/Contable.Domain/Enums/` - AccountType and EntrySide enums

### Application Layer (Use Cases)
- `src/Contable.Application/Services/AccountService.cs` - Account operations
- `src/Contable.Application/Services/JournalEntryService.cs` - Entry operations
- `src/Contable.Application/Interfaces/` - Repository contracts

### Infrastructure Layer (Data Access)
- `src/Contable.Infrastructure/Data/ContableDbContext.cs` - EF Core configuration
- `src/Contable.Infrastructure/Repositories/` - Repository implementations

### Presentation Layer (UI)
- `src/Contable.Desktop/ViewModels/` - MVVM ViewModels
- `src/Contable.Desktop/Views/` - XAML views (UserControls)
- `src/Contable.Desktop/App.xaml.cs` - DI configuration

## Common Vibe Coding Tasks

### Adding a New Account Type
1. Add enum value to `Domain/Enums/AccountType.cs`
2. Update `Account.GetNormalBalanceSide()` logic if needed
3. UI will automatically reflect the new type

### Adding a New Field to Account
1. Add property to `Domain/Entities/Account.cs`
2. Update `Infrastructure/Data/ContableDbContext.cs` configuration
3. Run migration: `dotnet ef migrations add AddFieldName`
4. Update `Desktop/Views/AccountsView.xaml` to display the field

### Creating a New Report View
1. Create ViewModel in `Desktop/ViewModels/`
2. Create UserControl in `Desktop/Views/`
3. Add service method in `Application/Services/` if needed
4. Add tab to `MainWindow.xaml`

### Adding Business Validation
1. Add validation method to entity in `Domain/Entities/`
2. Call validation in service method in `Application/Services/`
3. Display error in ViewModel's StatusMessage property

## Database Migrations

Currently using `EnsureCreated()` which auto-creates tables.

For production, use EF Core migrations:

```bash
cd src/Contable.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../Contable.Desktop
dotnet ef database update --startup-project ../Contable.Desktop
```

## Styling Tips for WPF

Current theme uses:
- Primary color: `#512BD4` (purple)
- Accent buttons: White text on primary background
- DataGrid: Alternating row backgrounds (#F5F5F5)
- GroupBox headers for section organization

### To customize colors:
Edit `src/Contable.Desktop/App.xaml` and add resources:

```xml
<Application.Resources>
    <SolidColorBrush x:Key="PrimaryBrush" Color="#512BD4"/>
    <SolidColorBrush x:Key="AccentBrush" Color="#YOUR_COLOR"/>
</Application.Resources>
```

Then reference in XAML:
```xml
<Button Background="{StaticResource PrimaryBrush}"/>
```

## Testing the Application

### Manual Testing Workflow
1. Start app: `dotnet run --project Contable.Desktop`
2. Create 2-3 accounts
3. Create a balanced journal entry
4. View ledger for one account
5. Verify running balance is correct

### Automated Testing (Future)
Consider adding:
- Unit tests for Domain entities validation
- Integration tests for Repositories
- ViewModel tests with mocked services

## Common Gotchas

### 1. Namespace Conflicts
- `Application` namespace conflicts with `System.Windows.Application`
- Solution: Use aliases (`WpfApp = System.Windows.Application`)

### 2. Async in Constructors
- Can't use async/await in constructor
- Solution: Use command initialization or loaded events

### 3. Balance Calculation
- Remember: sign depends on account's normal balance side
- Asset/Expense: Debit increases, Credit decreases
- Liability/Equity/Income: Credit increases, Debit decreases

## Next Steps for Development

1. **Add data entry dialog** for creating journal entries with better UX
2. **Implement search/filter** functionality for accounts and entries
3. **Add reports** (Balance Sheet, Income Statement, Trial Balance)
4. **Export functionality** (CSV, PDF export for reports)
5. **Backup/Restore** (SQLite file management)
6. **Period closing** (lock entries from previous periods)
7. **Charts and visualizations** (expense trends, account balances over time)

## Performance Considerations

- Current implementation loads all data into memory (fine for home use)
- For larger datasets, implement pagination in repositories
- Consider adding indexes to frequently queried columns
- Use `.AsNoTracking()` for read-only queries in EF Core

## Security Considerations

- Database is stored in user's local app data (not accessible to other users)
- No encryption currently (not needed for home use)
- Consider adding password protection if sharing the computer
