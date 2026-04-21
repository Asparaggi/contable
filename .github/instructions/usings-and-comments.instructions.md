---
applyTo: "**/*.cs"
description: "Use when editing C# files. Enforce clean using directives and minimal English comments with good/bad examples."
---

# Using Directives Policy

Apply after every C# edit:

1. Remove unused using directives.
2. Keep using directives alphabetically sorted.
3. Keep `System.*` namespaces first when explicit usings are needed.
4. Do not add unnecessary `System.*` usings in this project because implicit usings are enabled.
5. Avoid extra blank lines between usings unless a clear grouping is justified.

## Example ordering

```csharp
using System.Collections.ObjectModel;
using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
```

## Good and bad using blocks

Good:

```csharp
using System.Collections.ObjectModel;
using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;

namespace Contable.Desktop.ViewModels;
```

Bad:

```csharp
using Contable.Domain.Entities;
using System.Collections.ObjectModel;
using System.Linq;
using Contable.Application.Interfaces;

namespace Contable.Desktop.ViewModels;
```

## Verification hints

- Manual check: each using is required and sorted.
- IDE hints: remove/sort usings and fix IDE0005/IDE0065 warnings.

# Comment Policy

## Default behavior

Start with zero comments. Add comments only when needed to explain non-obvious intent, constraints, or trade-offs.

## Comment only when

- Business rule is not self-evident from code.
- There is a workaround for framework/platform behavior.
- There is an important invariant that could be broken during maintenance.

## Do not comment

- Obvious steps, trivial assignments, or method names that already explain intent.
- Imports/usings.
- Redundant narration of what the code is already expressing.

## Examples

Bad - unnecessary comments:

```csharp
// Import the namespace
using System.Collections.Generic;

// Define the Account class
public class Account
{
    // Account ID
    public int Id { get; set; }

    // Account name
    public string Name { get; set; }

    // Calculate the balance
    public decimal CalculateBalance()
    {
        // Return the result
        return Debit - Credit;
    }
}
```

Good - minimal, meaningful comments:

```csharp
using System.Collections.Generic;

public class Account
{
    public int Id { get; set; }
    public string Name { get; set; }

    // Balance = Debit - Credit (accounting convention for asset accounts)
    public decimal CalculateBalance()
    {
        return Debit - Credit;
    }
}
```