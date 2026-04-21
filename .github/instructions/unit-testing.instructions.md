---
applyTo: "src/**/*Tests*/**/*.cs"
description: "Use when creating, editing, or reviewing unit tests. Enforce xUnit + Shouldly + NSubstitute + WireUp + AAA standards."
---

# Unit Testing Standards

## Framework stack

- xUnit for test framework.
- Shouldly for assertions.
- NSubstitute for mocks/stubs.

## Naming conventions

- Test class: `{ClassName}_When_{Scenario}`.
- Test method (conditional): `If_{Condition}_Then_{ExpectedOutcome}`.
- Test method (straightforward): `Then_{ExpectedOutcome}`.

## Required test structure

All tests must follow Arrange/Act/Assert with explicit comments:

```csharp
[Fact]
public async Task If_CodeAlreadyExists_Then_ThrowsDuplicateException()
{
    // Arrange
    var wireUp = new WireUp();

    // Act
    var act = async () => await wireUp.AccountService.CreateAccountAsync("ACC001", "Test", AccountType.Asset);

    // Assert
    await act.ShouldThrowAsync<DuplicateAccountCodeException>();
}
```

## WireUp pattern (required)

- Use one nested `WireUp` class per test class.
- `WireUp` must create substitutes, expose them as properties, and build the SUT.
- Instantiate a fresh `WireUp` inside each test.
- Do not use Setup methods.

Reference implementation:
- `src/Contable.Application.Tests/Services/AccountService_When_CreatingAccount.cs`

## Assertion style

Prefer Shouldly fluent assertions:

```csharp
result.ShouldNotBeNull();
result.Code.ShouldBe("ACC001");
await act.ShouldThrowAsync<InvalidOperationException>();
```

Avoid traditional Assert style when an equivalent Shouldly assertion exists.

## Mock setup style

Use NSubstitute directly through `WireUp` dependencies:

```csharp
wireUp.Repository.AddAsync(Arg.Any<Account>()).Returns(x => x.Arg<Account>());
wireUp.Repository.ExistsAsync(Arg.Any<string>()).Returns(false);
```

## Anti-patterns to avoid

Do not do this:

```csharp
[SetUp]
public void Setup() { }
```

Do not use shared test-level dependency fields as mutable state.

Do not do this:

```csharp
Assert.Equal(expected, actual);
```

Prefer this:

```csharp
actual.ShouldBe(expected);
```

## Test review checklist

1. Is naming aligned with class/method conventions?
2. Does each test include `// Arrange`, `// Act`, `// Assert`?
3. Is `WireUp` used correctly?
4. Are Shouldly and NSubstitute used consistently?