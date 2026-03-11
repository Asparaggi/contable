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

    [Fact]
    public async Task Then_SetsCreatedDateToNow()
    {
        // Arrange
        var wireUp = new WireUp();
        var beforeCreation = DateTime.Now.AddSeconds(-1);
        wireUp.Repository.ExistsAsync(Arg.Any<string>()).Returns(false);
        wireUp.Repository.AddAsync(Arg.Any<Account>()).Returns(x => x.Arg<Account>());

        // Act
        var result = await wireUp.AccountService.CreateAccountAsync("ACC001", "Test", AccountType.Asset);

        // Assert
        result.CreatedDate.ShouldBeGreaterThan(beforeCreation);
        result.CreatedDate.ShouldBeLessThanOrEqualTo(DateTime.Now);
    }
}
