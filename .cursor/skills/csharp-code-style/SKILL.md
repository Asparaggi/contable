---
name: csharp-code-style
description: Enforces C# modern code style conventions. Use when creating, editing, or reviewing C# code to ensure consistent modern syntax.
---

# C# Code Style

## 1. Collection Expressions (C# 12+)

Use collection expression syntax `[]` instead of `new()`:

**Good:**
```csharp
List<string> names = [];
ICollection<EntryLine> lines = [];
ObservableCollection<Account> accounts = [];
```

**Bad:**
```csharp
List<string> names = new();
ICollection<EntryLine> lines = new List<EntryLine>();
ObservableCollection<Account> accounts = new ObservableCollection<Account>();
```

Also applies to initialization with values:

**Good:**
```csharp
var numbers = new[] { 1, 2, 3 };  // Array
List<int> numbers = [1, 2, 3];    // List
```

**Bad:**
```csharp
var numbers = new List<int> { 1, 2, 3 };
```

## 2. Static Members

Properties, fields, and methods that do NOT access instance state must be `static`:

**Good:**
```csharp
private static bool IsUniqueConstraintViolation(DbUpdateException ex)
{
    return ex.InnerException?.Message.Contains("UNIQUE constraint failed") ?? false;
}

private static readonly string DefaultCurrency = "EUR";
```

**Bad:**
```csharp
private bool IsUniqueConstraintViolation(DbUpdateException ex)
{
    return ex.InnerException?.Message.Contains("UNIQUE constraint failed") ?? false;
}
```

## 3. Primary Constructors (C# 12+)

Use primary constructors to inject dependencies:

**Good:**
```csharp
public class AccountService(IAccountRepository repository) : IAccountService
{
    public async Task<Account?> GetAccountByIdAsync(int id)
    {
        return await repository.GetByIdAsync(id);
    }
}
```

**Bad:**
```csharp
public class AccountService : IAccountService
{
    private readonly IAccountRepository _repository;

    public AccountService(IAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<Account?> GetAccountByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}
```

### When NOT to use primary constructors

- Entity classes / DTOs with many public settable properties
- Classes where constructor parameters need validation logic
- Classes inheriting from a base that already has a complex constructor

## 4. Switch Expressions

Use switch expressions (`=>`) instead of switch statements:

**Good:**
```csharp
public EntrySide GetNormalBalanceSide() => Type switch
{
    AccountType.Asset => EntrySide.Debit,
    AccountType.Expense => EntrySide.Debit,
    AccountType.Liability => EntrySide.Credit,
    AccountType.Equity => EntrySide.Credit,
    AccountType.Income => EntrySide.Credit,
    _ => throw new ArgumentOutOfRangeException()
};
```

**Bad:**
```csharp
public EntrySide GetNormalBalanceSide()
{
    switch (Type)
    {
        case AccountType.Asset:
            return EntrySide.Debit;
        case AccountType.Expense:
            return EntrySide.Debit;
        case AccountType.Liability:
            return EntrySide.Credit;
        case AccountType.Equity:
            return EntrySide.Credit;
        case AccountType.Income:
            return EntrySide.Credit;
        default:
            throw new ArgumentOutOfRangeException();
    }
}
```

Also applies to pattern matching:

**Good:**
```csharp
var message = result switch
{
    true => "Account deactivated",
    false => "Account not found"
};

var discount = customer switch
{
    { IsPremium: true, Years: > 5 } => 0.20m,
    { IsPremium: true } => 0.10m,
    _ => 0m
};
```

## 5. Implicit Typing (var)

Use `var` when the type is obvious or irrelevant:

**Good:**
```csharp
var account = new Account();
var accounts = await _repository.GetAllAsync();
var query = _context.Accounts.AsQueryable();
var lines = entry.Lines.Where(l => l.Side == EntrySide.Debit);
```

**Bad:**
```csharp
Account account = new Account();
IEnumerable<Account> accounts = await _repository.GetAllAsync();
IQueryable<Account> query = _context.Accounts.AsQueryable();
```

### When explicit type IS acceptable

- When `var` would be ambiguous or reduce readability:

```csharp
decimal runningBalance = 0;  // var would infer int
IAccountRepository repository = Substitute.For<IAccountRepository>();  // Clarifies mock type
```

## 6. Additional Modern Patterns

### Expression-bodied members

For single-expression methods and properties:

**Good:**
```csharp
public Task<Account?> GetAccountByIdAsync(int id)
    => _repository.GetByIdAsync(id);

public bool IsActive => Status == AccountStatus.Active;
```

### Target-typed new

When the type is clear from context:

**Good:**
```csharp
Account account = new() { Code = "ACC001" };
```

### Null-conditional and null-coalescing

**Good:**
```csharp
var name = account?.Name ?? "Unknown";
var count = list?.Count ?? 0;
```

### String interpolation over concatenation

**Good:**
```csharp
throw new InvalidOperationException($"Account with code '{code}' not found");
```

**Bad:**
```csharp
throw new InvalidOperationException("Account with code '" + code + "' not found");
```

## Summary Table

| Pattern | Use | Avoid |
|---|---|---|
| Collections | `[]` | `new()` / `new List<T>()` |
| Non-instance members | `static` | Instance method/field |
| DI constructors | Primary constructor | Field + constructor |
| Switch | Switch expression `=>` | Switch statement |
| Type declaration | `var` | Explicit type |
