---
name: clean-usings
description: Enforces clean and ordered using statements. Use after any code changes to ensure using directives are necessary and properly sorted.
---

# Clean Usings Policy

## Core Principles

After creating or modifying any C# file:

1. **Remove unused usings** - only include directives that are actually used
2. **Sort alphabetically** - follow .NET conventions for ordering
3. **No blank lines** - between using statements (unless separating groups)

## Sorting Convention

Follow the standard .NET convention:

### Order 1: System namespaces first (alphabetically)
```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
```

### Order 2: Other namespaces (alphabetically)
```csharp
using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shouldly;
```

### Complete Example

**Good:**
```csharp
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contable.Application.Interfaces;
using Contable.Domain.Entities;
using Contable.Domain.Enums;

namespace Contable.Desktop.ViewModels;
```

**Bad (unsorted, unused):**
```csharp
using Contable.Domain.Entities;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Linq;  // ← Unused
using Contable.Application.Interfaces;
using CommunityToolkit.Mvvm.Input;

namespace Contable.Desktop.ViewModels;
```

## When to Apply

Apply this policy:
- ✅ After creating a new C# file
- ✅ After modifying existing C# code
- ✅ After refactoring or renaming
- ✅ Before committing changes
- ✅ When reviewing code

Do NOT apply to:
- ❌ Files you haven't modified
- ❌ Third-party library code
- ❌ Auto-generated files

## How to Verify

### Manual verification:
1. Check each using statement is actually used in the file
2. Verify System.* namespaces are first
3. Verify all usings are alphabetically sorted within their group

### Visual Studio / Rider IDE:
- These IDEs show unused usings in gray
- Right-click → "Remove and Sort Usings" (Ctrl+R, Ctrl+G in VS)

### Roslyn analyzers:
- IDE0005: Remove unnecessary using directives
- IDE0065: Using directives placement

## Special Cases

### Implicit Usings (C# 10+)

If `<ImplicitUsings>enable</ImplicitUsings>` is in the .csproj:
- `System`, `System.Collections.Generic`, `System.Linq`, etc. are auto-included
- Don't add them explicitly unless needed for disambiguation

**This project uses implicit usings** - don't add System namespaces unless necessary.

### Global Usings

If using `global using`:
- Place in separate file (e.g., `GlobalUsings.cs`)
- Sort by same rules
- Only for truly global namespaces

### Static Usings

```csharp
using static System.Math;  // ← After regular usings, before namespace
```

## Example Refactoring

**Before:**
```csharp
using Contable.Domain.Entities;
using System.Text;  // ← Unused
using Contable.Application.Services;
using System.Collections.ObjectModel;
using Microsoft.Extensions.DependencyInjection;
using Contable.Domain.Enums;

namespace Contable.Desktop.ViewModels;
```

**After:**
```csharp
using System.Collections.ObjectModel;
using Contable.Application.Services;
using Contable.Domain.Entities;
using Contable.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace Contable.Desktop.ViewModels;
```

## Benefits

1. **Cleaner code** - no clutter from unused imports
2. **Faster compilation** - compiler doesn't resolve unused namespaces
3. **Better IntelliSense** - less namespace pollution
4. **Easier code review** - clear what dependencies exist
5. **Standard compliance** - follows .NET conventions

## Integration with Other Skills

This policy complements:
- `comment-policy` - both focus on code cleanliness
- `docs-in-english` - both enforce consistency standards

## Tools Support

This can be automated with:
- **Visual Studio:** Ctrl+R, Ctrl+G
- **Rider:** Code cleanup profiles
- **dotnet format:** `dotnet format --include <file>`
- **EditorConfig:** Configure IDE0005, IDE0065 rules

However, as an AI assistant, apply these rules manually when editing files.
