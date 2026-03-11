---
name: unit-testing-standards
description: Enforces unit testing standards using Shouldly, NSubstitute, and WireUp pattern. Use when creating, editing, or reviewing unit tests to ensure consistency with project testing conventions.
---

# Unit Testing Standards

## Testing Framework

Use **xUnit** as the testing framework with:
- **Shouldly** for assertions (fluent, readable assertions)
- **NSubstitute** for mocking dependencies

## Project Structure

Test projects should:
- Follow naming convention: `[ProjectName].Tests` (e.g., `Contable.Application.Tests`)
- Reference the project being tested
- Include NuGet packages: `xunit`, `xunit.runner.visualstudio`, `Shouldly`, `NSubstitute`

## Test Class Naming Convention

### Format: `{ClassName}_When_{Scenario}`

**Examples:**
```csharp
public class AccountService_When_CreatingAccount { }
public class JournalEntryService_When_ValidatingEntry { }
public class Account_When_CalculatingBalance { }
```

## Test Method Naming Convention

### Format 1 (Complex): `If_{Condition}_Then_{ExpectedOutcome}`

**Examples:**
```csharp
[Fact]
public async Task If_AccountCodeExists_Then_ThrowsException() { }

[Fact]
public async Task If_EntryIsNotBalanced_Then_ValidationFails() { }
```

### Format 2 (Simple): `Then_{ExpectedOutcome}`

Use for straightforward scenarios without complex conditions:

```csharp
[Fact]
public async Task Then_ReturnsAllActiveAccounts() { }

[Fact]
public async Task Then_CreatesAccountSuccessfully() { }
```

## WireUp Pattern

Each test class must have an internal `WireUp` nested class that:
- Initializes all mocks
- Exposes mocks as properties
- Creates the System Under Test (named after the class being tested)

**DO NOT use Setup methods** - WireUp replaces traditional Setup.

### WireUp Structure

```csharp
public class ServiceName_When_Scenario
{
    internal class WireUp
    {
        // Mocked dependencies as properties
        public IRepository Repository { get; }
        public IOtherDependency OtherDependency { get; }
        
        // System Under Test (named after the class being tested)
        public ServiceName ServiceName { get; }
        
        public WireUp()
        {
            // Initialize mocks
            Repository = Substitute.For<IRepository>();
            OtherDependency = Substitute.For<IOtherDependency>();
            
            // Create instance with mocked dependencies
            ServiceName = new ServiceName(Repository, OtherDependency);
        }
    }
    
    // Tests use WireUp instances
}
```

## Arrange-Act-Assert Pattern

ALL tests must follow the AAA pattern with **explicit comments**:

```csharp
[Fact]
public async Task If_AccountExists_Then_ThrowsException()
{
    // Arrange
    var wireUp = new WireUp();
    wireUp.Repository.ExistsAsync("ACC001").Returns(true);
    
    // Act
    var act = async () => await wireUp.AccountService.CreateAccountAsync("ACC001", "Test", AccountType.Asset);
    
    // Assert
    await act.ShouldThrowAsync<InvalidOperationException>();
}
```

## Assertion Style (Shouldly)

Use Shouldly's fluent syntax:

**Good:**
```csharp
// Assert
result.ShouldNotBeNull();
result.Code.ShouldBe("ACC001");
result.IsActive.ShouldBeTrue();
accounts.Count.ShouldBe(5);
await act.ShouldThrowAsync<InvalidOperationException>();
```

**Bad (traditional Assert):**
```csharp
// Assert
Assert.NotNull(result);
Assert.Equal("ACC001", result.Code);
Assert.True(result.IsActive);
```

## Mock Configuration (NSubstitute)

Use NSubstitute syntax for mock setup:

```csharp
// Arrange
wireUp.Repository.GetByIdAsync(1).Returns(expectedAccount);
wireUp.Repository.ExistsAsync(Arg.Any<string>()).Returns(false);
wireUp.Repository.AddAsync(Arg.Any<Account>()).Returns(x => x.Arg<Account>());
```

## Complete Example

```csharp
using Contable.Application.Interfaces;
using Contable.Application.Services;
using Contable.Domain.Entities;
using Contable.Domain.Enums;
using NSubstitute;
using Shouldly;

namespace Contable.Application.Tests.Services;

public class AccountService_When_CreatingAccount
{
    internal class WireUp
    {
        public IAccountRepository Repository { get; }
        public AccountService AccountService { get; }

        public WireUp()
        {
            Repository = Substitute.For<IAccountRepository>();
            AccountService = new AccountService(Repository);
        }
    }

    [Fact]
    public async Task If_CodeAlreadyExists_Then_ThrowsException()
    {
        // Arrange
        var wireUp = new WireUp();
        wireUp.Repository.ExistsAsync("ACC001").Returns(true);

        // Act
        var act = async () => await wireUp.AccountService.CreateAccountAsync("ACC001", "Test Account", AccountType.Asset);

        // Assert
        await act.ShouldThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Then_CreatesAccountWithCorrectProperties()
    {
        // Arrange
        var wireUp = new WireUp();
        wireUp.Repository.ExistsAsync(Arg.Any<string>()).Returns(false);
        wireUp.Repository.AddAsync(Arg.Any<Account>()).Returns(x => x.Arg<Account>());

        // Act
        var result = await wireUp.AccountService.CreateAccountAsync("ACC001", "Test Account", AccountType.Asset);

        // Assert
        result.ShouldNotBeNull();
        result.Code.ShouldBe("ACC001");
        result.Name.ShouldBe("Test Account");
        result.Type.ShouldBe(AccountType.Asset);
        result.IsActive.ShouldBeTrue();
    }

    [Fact]
    public async Task Then_CallsRepositoryAdd()
    {
        // Arrange
        var wireUp = new WireUp();
        wireUp.Repository.ExistsAsync(Arg.Any<string>()).Returns(false);
        wireUp.Repository.AddAsync(Arg.Any<Account>()).Returns(x => x.Arg<Account>());

        // Act
        await wireUp.AccountService.CreateAccountAsync("ACC001", "Test", AccountType.Asset);

        // Assert
        await wireUp.Repository.Received(1).AddAsync(Arg.Is<Account>(a => a.Code == "ACC001"));
    }
}
```

## Key Points

1. **One WireUp per test class** - each scenario group has its own WireUp
2. **Instantiate WireUp in each test** - `var wireUp = new WireUp();`
3. **Configure mocks per test** - set up specific behaviors in the Arrange section
4. **Always include AAA comments** - `// Arrange`, `// Act`, `// Assert`
5. **Use Shouldly for all assertions** - consistent, readable syntax
6. **Use NSubstitute for all mocks** - simple, powerful mocking

## Test Organization

```
Contable.Application.Tests/
├── Services/
│   ├── AccountService_When_CreatingAccount.cs
│   ├── AccountService_When_UpdatingAccount.cs
│   ├── JournalEntryService_When_CreatingEntry.cs
│   └── JournalEntryService_When_ValidatingBalance.cs
└── Domain/
    ├── Account_When_CalculatingBalance.cs
    └── JournalEntry_When_Validating.cs
```

## Benefits of This Pattern

1. **WireUp reduces boilerplate** - mock initialization happens once
2. **Clear test structure** - naming convention describes scenario
3. **Easy to read** - Shouldly assertions read like English
4. **Isolated tests** - each test creates its own WireUp instance
5. **Discoverable** - test names clearly communicate intent
6. **Mockable** - interfaces enable complete isolation

## Anti-Patterns to Avoid

❌ **No Setup methods:**
```csharp
// BAD
[SetUp]
public void Setup() { }
```

❌ **No shared mock instances:**
```csharp
// BAD
private IRepository _repository;  // Shared across tests
```

❌ **No traditional Assert:**
```csharp
// BAD
Assert.Equal(expected, actual);

// GOOD
actual.ShouldBe(expected);
```

❌ **No inline mock creation:**
```csharp
// BAD
var repo = Substitute.For<IRepository>();
var service = new Service(repo);

// GOOD
var wireUp = new WireUp();
wireUp.Repository.DoSomething().Returns(value);
```
