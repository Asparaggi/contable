using Contable.Application.Interfaces;
using Contable.Application.Services;
using Contable.Domain.Entities;
using Contable.Domain.Enums;
using NSubstitute;
using Shouldly;

namespace Contable.Application.Tests.Services;

public class JournalEntryService_When_CreatingEntry
{
    internal class WireUp
    {
        public IJournalEntryRepository EntryRepository { get; }
        public IAccountRepository AccountRepository { get; }
        public JournalEntryService JournalEntryService { get; }

        public WireUp()
        {
            EntryRepository = Substitute.For<IJournalEntryRepository>();
            AccountRepository = Substitute.For<IAccountRepository>();
            JournalEntryService = new JournalEntryService(EntryRepository, AccountRepository);
        }
    }

    [Fact]
    public async Task If_AccountNotFound_Then_ThrowsException()
    {
        // Arrange
        var wireUp = new WireUp();
        wireUp.AccountRepository.GetByIdAsync(1).Returns((Account?)null);

        var lines = new List<(int AccountId, EntrySide Side, decimal Amount, string? Note)>
        {
            (1, EntrySide.Debit, 100m, null),
            (2, EntrySide.Credit, 100m, null)
        };

        // Act
        var act = async () => await wireUp.JournalEntryService.CreateEntryAsync(DateTime.Today, "Test", lines);

        // Assert
        var exception = await act.ShouldThrowAsync<InvalidOperationException>();
        exception.Message.ShouldContain("not found");
    }

    [Fact]
    public async Task If_AccountIsInactive_Then_ThrowsException()
    {
        // Arrange
        var wireUp = new WireUp();
        var inactiveAccount = new Account
        {
            Id = 1,
            Code = "ACC001",
            Name = "Inactive Account",
            Type = AccountType.Asset,
            IsActive = false
        };
        wireUp.AccountRepository.GetByIdAsync(1).Returns(inactiveAccount);

        var lines = new List<(int AccountId, EntrySide Side, decimal Amount, string? Note)>
        {
            (1, EntrySide.Debit, 100m, null)
        };

        // Act
        var act = async () => await wireUp.JournalEntryService.CreateEntryAsync(DateTime.Today, "Test", lines);

        // Assert
        var exception = await act.ShouldThrowAsync<InvalidOperationException>();
        exception.Message.ShouldContain("not active");
    }

    [Fact]
    public async Task If_EntryIsUnbalanced_Then_ThrowsException()
    {
        // Arrange
        var wireUp = new WireUp();
        var account1 = new Account { Id = 1, Code = "ACC001", IsActive = true, Type = AccountType.Asset };
        var account2 = new Account { Id = 2, Code = "ACC002", IsActive = true, Type = AccountType.Liability };
        
        wireUp.AccountRepository.GetByIdAsync(1).Returns(account1);
        wireUp.AccountRepository.GetByIdAsync(2).Returns(account2);

        var unbalancedLines = new List<(int AccountId, EntrySide Side, decimal Amount, string? Note)>
        {
            (1, EntrySide.Debit, 100m, null),
            (2, EntrySide.Credit, 50m, null)
        };

        // Act
        var act = async () => await wireUp.JournalEntryService.CreateEntryAsync(DateTime.Today, "Unbalanced", unbalancedLines);

        // Assert
        var exception = await act.ShouldThrowAsync<InvalidOperationException>();
        exception.Message.ShouldContain("balanced");
    }

    [Fact]
    public async Task Then_CreatesBalancedEntrySuccessfully()
    {
        // Arrange
        var wireUp = new WireUp();
        var account1 = new Account { Id = 1, Code = "ACC001", IsActive = true, Type = AccountType.Asset };
        var account2 = new Account { Id = 2, Code = "ACC002", IsActive = true, Type = AccountType.Liability };
        
        wireUp.AccountRepository.GetByIdAsync(1).Returns(account1);
        wireUp.AccountRepository.GetByIdAsync(2).Returns(account2);
        wireUp.EntryRepository.AddAsync(Arg.Any<JournalEntry>()).Returns(x => x.Arg<JournalEntry>());

        var balancedLines = new List<(int AccountId, EntrySide Side, decimal Amount, string? Note)>
        {
            (1, EntrySide.Debit, 100m, "Test debit"),
            (2, EntrySide.Credit, 100m, "Test credit")
        };

        // Act
        var result = await wireUp.JournalEntryService.CreateEntryAsync(DateTime.Today, "Test Entry", balancedLines);

        // Assert
        result.ShouldNotBeNull();
        result.Description.ShouldBe("Test Entry");
        result.Lines.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Then_CallsRepositoryAdd()
    {
        // Arrange
        var wireUp = new WireUp();
        var account = new Account { Id = 1, Code = "ACC001", IsActive = true, Type = AccountType.Asset };
        
        wireUp.AccountRepository.GetByIdAsync(Arg.Any<int>()).Returns(account);
        wireUp.EntryRepository.AddAsync(Arg.Any<JournalEntry>()).Returns(x => x.Arg<JournalEntry>());

        var lines = new List<(int AccountId, EntrySide Side, decimal Amount, string? Note)>
        {
            (1, EntrySide.Debit, 100m, null),
            (1, EntrySide.Credit, 100m, null)
        };

        // Act
        await wireUp.JournalEntryService.CreateEntryAsync(DateTime.Today, "Test", lines);

        // Assert
        await wireUp.EntryRepository.Received(1).AddAsync(Arg.Is<JournalEntry>(e => e.Description == "Test"));
    }
}
