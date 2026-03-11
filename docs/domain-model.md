# Domain Model - Home Accounting System

## Core Entities

### 1. Account (Cuenta)
Represents a ledger account in the accounting system.

**Properties:**
- `Id` (int): Unique identifier
- `Code` (string): Account code (e.g., "1000", "5100")
- `Name` (string): Account name (e.g., "Cash", "Food Expenses")
- `Type` (AccountType enum): Asset, Liability, Equity, Income, Expense
- `IsActive` (bool): Whether the account is currently in use
- `CreatedDate` (DateTime): When the account was created

**Behaviors:**
- Calculate current balance based on all related entries
- Validate unique code constraint
- Determine normal balance side (debit or credit) based on type

### 2. JournalEntry (Asiento)
Represents a complete accounting transaction with multiple lines.

**Properties:**
- `Id` (int): Unique identifier
- `Date` (DateTime): Transaction date
- `Description` (string): Transaction description
- `Lines` (List<EntryLine>): Collection of debit/credit lines
- `CreatedDate` (DateTime): When the entry was created
- `IsBalanced` (bool): Computed property - validates double-entry rule

**Business Rules:**
- Must have at least 2 lines (one debit, one credit minimum)
- Sum of all debit amounts must equal sum of all credit amounts
- Cannot be saved if not balanced
- Date cannot be in the future

### 3. EntryLine (LineaAsiento)
Represents a single debit or credit line within a journal entry.

**Properties:**
- `Id` (int): Unique identifier
- `JournalEntryId` (int): Foreign key to parent entry
- `AccountId` (int): Foreign key to account
- `Side` (EntrySide enum): Debit or Credit
- `Amount` (decimal): Transaction amount (always positive)
- `Note` (string, optional): Additional notes for this line

**Business Rules:**
- Amount must be greater than zero
- Must reference a valid, active account
- Side must be either Debit or Credit

### 4. Enums

**AccountType:**
- Asset
- Liability
- Equity
- Income
- Expense

**EntrySide:**
- Debit (Debe)
- Credit (Haber)

## Domain Rules

### Double-Entry Accounting (Partida Doble)
For every journal entry:
```
SUM(Debit amounts) = SUM(Credit amounts)
```

This is the fundamental rule that ensures accounting integrity.

### Account Balance Calculation
Balance depends on account type and normal balance side:

**Debit-normal accounts (Asset, Expense):**
```
Balance = SUM(Debit entries) - SUM(Credit entries)
```

**Credit-normal accounts (Liability, Equity, Income):**
```
Balance = SUM(Credit entries) - SUM(Debit entries)
```

### Validation Rules
1. Account codes must be unique
2. Journal entries must be balanced before saving
3. Cannot delete accounts with existing entries
4. All amounts must be positive (side determines debit/credit)
5. Entry dates should be in chronological order (warning only)

## Entity Relationships

```mermaid
erDiagram
    ACCOUNT ||--o{ ENTRY_LINE : "has"
    JOURNAL_ENTRY ||--|{ ENTRY_LINE : "contains"
    
    ACCOUNT {
        int Id PK
        string Code UK
        string Name
        AccountType Type
        bool IsActive
        DateTime CreatedDate
    }
    
    JOURNAL_ENTRY {
        int Id PK
        DateTime Date
        string Description
        DateTime CreatedDate
    }
    
    ENTRY_LINE {
        int Id PK
        int JournalEntryId FK
        int AccountId FK
        EntrySide Side
        decimal Amount
        string Note
    }
```

## Common Operations

### Create Journal Entry
1. Create JournalEntry with date and description
2. Add EntryLine for each debit
3. Add EntryLine for each credit
4. Validate balance (sum debits = sum credits)
5. Save transaction atomically

### Query Account Balance
1. Get all EntryLines for the account
2. Sum debits and credits separately
3. Calculate balance based on account type's normal side
4. Return current balance

### View Account Ledger (Mayor)
1. Get all EntryLines for an account
2. Order by JournalEntry.Date chronologically
3. Calculate running balance after each entry
4. Display: Date, Description, Debit, Credit, Balance

### View General Journal (Libro Diario)
1. Get all JournalEntries ordered by Date
2. For each entry, show all associated EntryLines
3. Display: Date, Description, Account, Debit, Credit
4. Show totals for each entry

## Data Validation Layer

**Entity-level validations:**
- Account: Code format, name required, type valid
- JournalEntry: Date valid, description not empty, balanced
- EntryLine: Amount > 0, valid account reference, valid side

**Business-level validations:**
- Partida doble: enforced at save time
- Account uniqueness: enforced by database constraint
- Referential integrity: cannot delete accounts in use
