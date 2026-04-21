---
applyTo: "**/*.cs"
description: "Use when creating or editing C# code. Enforce Contable modern C# style with concrete good/bad examples."
---

# C# Coding Standards

## Preferred modern syntax

- Use collection expressions `[]` when target type is clear.
- Use primary constructors for dependency-injected services when no constructor logic is needed.
- Use switch expressions when clearer than switch statements.
- Use expression-bodied members for simple single-expression members.
- Mark members `static` when they do not access instance state.
- Prefer string interpolation over concatenation.

## Type usage

- Use `var` when type is obvious from the right-hand side or unimportant to readability.
- Use explicit types when `var` harms clarity or changes inferred numeric type.

## Good and bad style examples

Good:

```csharp
List<string> names = [];

public class AccountService(IAccountRepository repository) : IAccountService
{
    public Task<Account?> GetAccountByIdAsync(int id)
        => repository.GetByIdAsync(id);
}

var account = new Account();
throw new InvalidOperationException($"Account with code '{code}' not found");
```

Bad:

```csharp
List<string> names = new();

public class AccountService : IAccountService
{
    private readonly IAccountRepository _repository;

    public AccountService(IAccountRepository repository)
    {
        _repository = repository;
    }
}

Account account = new Account();
throw new InvalidOperationException("Account with code '" + code + "' not found");
```

## Primary constructor guidance

Use primary constructors for service classes such as:

```csharp
public class AccountService(IAccountRepository repository) : IAccountService
{
    public Task<Account?> GetAccountByIdAsync(int id)
        => repository.GetByIdAsync(id);
}
```

Avoid primary constructors for:
- Entities or DTOs with many settable properties.
- Classes requiring constructor validation logic.
- Cases where inheritance constructor flow becomes less clear.

## Switch expression guidance

Prefer:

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

## C# review checklist

1. Is modern syntax used where it improves clarity?
2. Are comments minimal and in English?
3. Were unnecessary refactors outside task scope avoided?