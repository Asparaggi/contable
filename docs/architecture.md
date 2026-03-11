# Project Architecture

## Pattern: Clean Architecture (Hexagonal/Onion)

This project uses **Clean Architecture**, not traditional layered architecture (3-tier). The fundamental difference is the **direction of dependencies**.

## 🎯 Golden Rule

> **Dependencies point only INWARD, toward the domain**

```
┌─────────────────────────────────────────┐
│        Desktop (UI Layer)               │  ← Knows EVERYTHING
│  - WPF Views                            │
│  - ViewModels                           │
│  - Composition Root (DI setup)          │
└──────────┬──────────────────────────────┘
           │ references
           ├─────────────┬─────────────┐
           │             │             │
           ▼             ▼             │
┌──────────────────┐ ┌─────────────────▼───┐
│   Application    │ │  Infrastructure     │
│  - Services      │ │  - Repositories     │
│  - Interfaces    │◄─┤  - DbContext        │
│  - Use Cases     │  │  - EF Core          │
└────────┬─────────┘  └─────────┬───────────┘
         │ references            │ references
         │             ┌─────────┘
         ▼             ▼
    ┌────────────────────────────┐
    │       Domain               │  ← Knows NOBODY
    │  - Entities (Account, etc) │
    │  - Enums                   │
    │  - Business Rules          │
    └────────────────────────────┘
```

## 📦 Project Dependencies

### Contable.Domain
```
References: NONE
```
**Why:** It's the pure business core. It doesn't depend on technology, frameworks, or infrastructure.

**Contains:**
- `Account`, `JournalEntry`, `EntryLine` (entities)
- `AccountType`, `EntrySide` (enums)
- Business rules (validations, balance calculation)

---

### Contable.Application
```
References: Domain
```
**Why:** Defines business use cases. It needs entities (Domain) but should NOT know how they're persisted.

**Contains:**
- `AccountService`, `JournalEntryService` (use cases)
- `IAccountRepository`, `IJournalEntryRepository` (INTERFACES - this is key)

**Critical point:** The **interfaces** are here, not in Infrastructure. This is dependency inversion.

---

### Contable.Infrastructure
```
References: Domain + Application
```
**Why:** 
- References `Domain` to work with entities
- References `Application` to **implement its interfaces**

**Contains:**
- `AccountRepository : IAccountRepository` (implements Application interface)
- `JournalEntryRepository : IJournalEntryRepository` (implementation)
- `ContableDbContext` (EF Core)
- SQLite configuration

**Critical point:** Infrastructure implements contracts defined by Application, that's why the reference goes from Infrastructure → Application, not the reverse.

---

### Contable.Desktop
```
References: Application + Infrastructure
```
**Why:** It's the **Composition Root** - the only place that assembles all the pieces.

**Responsibilities:**
1. Configure Dependency Injection
2. Register concrete implementations: `IAccountRepository` → `AccountRepository`
3. Initialize the database
4. Present the UI (ViewModels + Views)

**Critical point:** Desktop MUST know Infrastructure to perform the DI "wiring".

## 🔄 Dependency Flow Explained

### Why does Infrastructure reference Application?

```csharp
// In Application/Interfaces/IAccountRepository.cs
namespace Contable.Application.Interfaces;

public interface IAccountRepository  // ← Application DEFINES
{
    Task<Account?> GetByIdAsync(int id);
}
```

```csharp
// In Infrastructure/Repositories/AccountRepository.cs
using Contable.Application.Interfaces;  // ← Infrastructure IMPLEMENTS

public class AccountRepository : IAccountRepository
{
    // Implementation with EF Core
}
```

**Without this reference, Infrastructure couldn't implement the interface.**

### Why does Desktop reference Infrastructure?

```csharp
// In Desktop/App.xaml.cs
using Contable.Infrastructure;  // ← Required to call AddInfrastructure()

services.AddInfrastructure(databasePath);  // ← Registers AccountRepository, etc.
```

Look at what `AddInfrastructure()` does:

```12:18:src/Contable.Infrastructure/DependencyInjection.cs
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string databasePath)
    {
        services.AddDbContext<ContableDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IJournalEntryRepository, JournalEntryRepository>();
```

**This line is the key:**
```csharp
services.AddScoped<IAccountRepository, AccountRepository>();
//                 ↑ Application       ↑ Infrastructure
```

To write this, you need to know BOTH layers. Desktop is the only appropriate place to do this.

## 🆚 Comparison: 3-Tier vs Clean Architecture

### Traditional 3-Tier Architecture (20 years standard)

```
UI → BLL → DAL → Database
```

**Data flow:**
```
User clicks → UI → BLL.GetAccount() → DAL.Query() → Database
                                      ↑
                         BLL depends on DAL
```

**If you change DAL (SQLite → PostgreSQL):**
- BLL must be recompiled (because it references DAL)
- UI must be recompiled (because it references changed BLL)

---

### Clean Architecture (implemented in this project)

```
UI → Application ← Infrastructure → Database
     (Use Cases)   (implements interfaces)
```

**Data flow:**
```
User clicks → UI → Application.GetAccount() → IRepository → AccountRepository → Database
                                              ↑ interface     ↑ implementation
                                         (in Application)  (in Infrastructure)
```

**If you change Infrastructure (SQLite → PostgreSQL):**
- Application does NOT recompile (only knows the interface)
- UI only updates its reference to the new Infrastructure

## 🎓 Key Concepts to Remember

### 1. Interfaces in Application, NOT in Infrastructure

**Traditional (3-tier):**
```
BLL uses DAL interfaces → BLL depends on DAL
```

**Clean Architecture:**
```
Infrastructure implements Application interfaces → Infrastructure depends on Application
```

### 2. Desktop is the Composition Root

It's the **only place** where it's allowed (and necessary) to know concrete implementations:

```csharp
// Desktop is the only one that can do this:
services.AddScoped<IAccountRepository, AccountRepository>();
//                 ↑ abstraction         ↑ concrete
//               (Application)       (Infrastructure)
```

### 3. The Dependency Arrow Matters

```
3-Tier Architecture:
UI → BLL → DAL
(each layer depends on the next)

Clean Architecture:
UI → Application ← Infrastructure
    (Infrastructure depends on Application, not the reverse)
```

## 🔍 How to Verify Dependencies

```bash
# Application should NOT know Infrastructure
grep -r "using.*Infrastructure" src/Contable.Application/
# Result: no matches ✅

# Infrastructure SHOULD know Application
grep -r "using.*Application" src/Contable.Infrastructure/
# Result: several matches ✅

# Desktop knows both
grep -r "using.*Infrastructure\|using.*Application" src/Contable.Desktop/App.xaml.cs
# Result: both matches ✅
```

## 🚀 Practical Benefits for This Project

1. **Testing without DB:**
```csharp
// You can test AccountService without real DB
var fakeRepo = new FakeAccountRepository();
var service = new AccountService(fakeRepo);
```

2. **Multiple future frontends:**
- `Contable.Desktop` (current WPF)
- `Contable.WebApi` (future REST API)
- `Contable.Console` (future CLI)
- All share Application + Infrastructure

3. **Change DB without breaking business logic:**
- Create `Contable.Infrastructure.PostgreSQL`
- Application remains unchanged
- Only change which Infrastructure Desktop uses

## 📖 Resources to Learn More

- **Clean Architecture** (Uncle Bob, 2012): Book defining these principles
- **Dependency Inversion Principle** (SOLID): The "why" behind this architecture
- **Hexagonal Architecture** (Ports & Adapters): Same concept, different names

## 💡 Mnemonic Rule

**"The arrow points toward VALUE, not toward TOOLS"**

- Domain = VALUE (business rules)
- Application = VALUE (use cases)
- Infrastructure = TOOL (technical detail: SQLite, EF Core)
- Desktop = TOOL (technical detail: WPF)

Arrows point toward VALUE, never toward TOOLS.

---

This is simply an evolution in architectural thinking compared to traditional 3-tier patterns. The old approach wasn't "wrong", this is just more flexible and testable.
