# Arquitectura del Proyecto

## Patrón: Clean Architecture (Hexagonal/Onion)

Este proyecto usa **Clean Architecture**, no arquitectura en capas tradicional (3-tier). La diferencia fundamental es la **dirección de las dependencias**.

## 🎯 Regla de Oro

> **Las dependencias solo apuntan HACIA ADENTRO, hacia el dominio**

```
┌─────────────────────────────────────────┐
│        Desktop (UI Layer)               │  ← Conoce TODO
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
    │       Domain               │  ← No conoce a NADIE
    │  - Entities (Account, etc) │
    │  - Enums                   │
    │  - Business Rules          │
    └────────────────────────────┘
```

## 📦 Dependencias Entre Proyectos

### Contable.Domain
```
Referencias: NINGUNA
```
**Por qué:** Es el núcleo puro del negocio. No depende de tecnología, frameworks ni infraestructura.

**Contiene:**
- `Account`, `JournalEntry`, `EntryLine` (entidades)
- `AccountType`, `EntrySide` (enums)
- Reglas de negocio (validaciones, cálculo de balance)

---

### Contable.Application
```
Referencias: Domain
```
**Por qué:** Define los casos de uso del negocio. Necesita las entidades (Domain) pero NO debe conocer cómo se persisten.

**Contiene:**
- `AccountService`, `JournalEntryService` (casos de uso)
- `IAccountRepository`, `IJournalEntryRepository` (INTERFACES - esto es clave)

**Punto crítico:** Las **interfaces** están aquí, no en Infrastructure. Esto es inversión de dependencias.

---

### Contable.Infrastructure
```
Referencias: Domain + Application
```
**Por qué:** 
- Referencia `Domain` para trabajar con las entidades
- Referencia `Application` para **implementar sus interfaces**

**Contiene:**
- `AccountRepository : IAccountRepository` (implementación de la interfaz de Application)
- `JournalEntryRepository : IJournalEntryRepository` (implementación)
- `ContableDbContext` (EF Core)
- Configuración de SQLite

**Punto crítico:** Infrastructure implementa contratos definidos por Application, por eso la referencia va de Infrastructure → Application, no al revés.

---

### Contable.Desktop
```
Referencias: Application + Infrastructure
```
**Por qué:** Es el **Composition Root** - el único lugar que ensambla todas las piezas.

**Responsabilidades:**
1. Configurar Dependency Injection
2. Registrar implementaciones concretas: `IAccountRepository` → `AccountRepository`
3. Inicializar la base de datos
4. Presentar la UI (ViewModels + Views)

**Punto crítico:** Desktop DEBE conocer Infrastructure para poder hacer el "wiring" del DI.

## 🔄 Flujo de Dependencias Explicado

### ¿Por qué Infrastructure referencia Application?

```csharp
// En Application/Interfaces/IAccountRepository.cs
namespace Contable.Application.Interfaces;

public interface IAccountRepository  // ← Application DEFINE
{
    Task<Account?> GetByIdAsync(int id);
}
```

```csharp
// En Infrastructure/Repositories/AccountRepository.cs
using Contable.Application.Interfaces;  // ← Infrastructure IMPLEMENTA

public class AccountRepository : IAccountRepository
{
    // Implementación con EF Core
}
```

**Sin esta referencia, Infrastructure no podría implementar la interfaz.**

### ¿Por qué Desktop referencia Infrastructure?

```csharp
// En Desktop/App.xaml.cs
using Contable.Infrastructure;  // ← Necesario para llamar AddInfrastructure()

services.AddInfrastructure(databasePath);  // ← Registra AccountRepository, etc.
```

Mira qué hace `AddInfrastructure()`:

```12:18:src/Contable.Infrastructure/DependencyInjection.cs
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string databasePath)
    {
        services.AddDbContext<ContableDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IJournalEntryRepository, JournalEntryRepository>();
```

**Esta línea es la clave:**
```csharp
services.AddScoped<IAccountRepository, AccountRepository>();
//                 ↑ Application       ↑ Infrastructure
```

Para escribir esto, necesitas conocer AMBAS capas. Desktop es el único lugar apropiado para hacerlo.

## 🆚 Comparación: 3-Tier vs Clean Architecture

### Arquitectura 3-Tier Tradicional (lo que has usado 20 años)

```
UI → BLL → DAL → Database
```

**Flujo de datos:**
```
User clicks → UI → BLL.GetAccount() → DAL.Query() → Database
                                      ↑
                         BLL depende de DAL
```

**Si cambias DAL (SQLite → PostgreSQL):**
- BLL se debe recompilar (porque referencia DAL)
- UI se debe recompilar (porque referencia BLL que cambió)

---

### Clean Architecture (lo que implementé)

```
UI → Application ← Infrastructure → Database
     (Use Cases)   (implementa interfaces)
```

**Flujo de datos:**
```
User clicks → UI → Application.GetAccount() → IRepository → AccountRepository → Database
                                              ↑ interface     ↑ implementation
                                         (en Application)  (en Infrastructure)
```

**Si cambias Infrastructure (SQLite → PostgreSQL):**
- Application NO se recompila (solo conoce la interfaz)
- UI solo actualiza su referencia a la nueva Infrastructure

## 🎓 Conceptos Clave para Recordar

### 1. Interfaces en Application, NO en Infrastructure

**Tradicional (3-tier):**
```
BLL usa interfaces de DAL → BLL depende de DAL
```

**Clean Architecture:**
```
Infrastructure implementa interfaces de Application → Infrastructure depende de Application
```

### 2. Desktop es el Composition Root

Es el **único lugar** donde está permitido (y necesario) conocer implementaciones concretas:

```csharp
// Desktop es el único que puede hacer esto:
services.AddScoped<IAccountRepository, AccountRepository>();
//                 ↑ abstracción         ↑ concreto
//               (Application)       (Infrastructure)
```

### 3. La Flecha de Dependencia Importa

```
Arquitectura 3-Tier:
UI → BLL → DAL
(cada capa depende de la siguiente)

Clean Architecture:
UI → Application ← Infrastructure
    (Infrastructure depende de Application, no al revés)
```

## 🔍 Cómo Verificar las Dependencias

```bash
# Application no debe conocer Infrastructure
grep -r "using.*Infrastructure" src/Contable.Application/
# Resultado: ningún match ✅

# Infrastructure SÍ debe conocer Application
grep -r "using.*Application" src/Contable.Infrastructure/
# Resultado: varios matches ✅

# Desktop conoce ambas
grep -r "using.*Infrastructure\|using.*Application" src/Contable.Desktop/App.xaml.cs
# Resultado: ambos matches ✅
```

## 🚀 Beneficios Prácticos para Este Proyecto

1. **Testing sin BD:**
```csharp
// Puedes testear AccountService sin BD real
var fakeRepo = new FakeAccountRepository();
var service = new AccountService(fakeRepo);
```

2. **Múltiples frontends futuros:**
- `Contable.Desktop` (WPF actual)
- `Contable.WebApi` (API REST futuro)
- `Contable.Console` (CLI futuro)
- Todos comparten Application + Infrastructure

3. **Cambiar BD sin romper negocio:**
- Creas `Contable.Infrastructure.PostgreSQL`
- Application sigue igual
- Solo cambias qué Infrastructure usa Desktop

## 📖 Recursos para Entender Mejor

- **Clean Architecture** (Uncle Bob, 2012): Libro que define estos principios
- **Dependency Inversion Principle** (SOLID): El "por qué" de esta arquitectura
- **Hexagonal Architecture** (Ports & Adapters): Mismo concepto, nombres diferentes

## 💡 Regla Mnemotécnica

**"La flecha va hacia donde está la VALUE, no hacia donde está el TOOL"**

- Domain = VALUE (reglas de negocio)
- Application = VALUE (casos de uso)
- Infrastructure = TOOL (detalle técnico: SQLite, EF Core)
- Desktop = TOOL (detalle técnico: WPF)

Las flechas apuntan hacia el VALUE, nunca hacia los TOOLS.

---

¿Tiene más sentido ahora por qué rompí con tu patrón de 20 años? 😄 Es simplemente una evolución del pensamiento arquitectónico, no que lo anterior estuviera "mal".
