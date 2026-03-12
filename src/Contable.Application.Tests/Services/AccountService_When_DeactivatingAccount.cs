using Contable.Application.Interfaces;
using Contable.Application.Services;
using NSubstitute;
using Shouldly;

namespace Contable.Application.Tests.Services;

public class AccountService_When_DeactivatingAccount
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
    public async Task If_AccountExists_Then_ReturnsTrue()
    {
        // Arrange
        var wireUp = new WireUp();
        wireUp.Repository.DeactivateAsync(1).Returns(true);

        // Act
        var result = await wireUp.AccountService.DeactivateAccountAsync(1);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public async Task If_AccountDoesNotExist_Then_ReturnsFalse()
    {
        // Arrange
        var wireUp = new WireUp();
        wireUp.Repository.DeactivateAsync(999).Returns(false);

        // Act
        var result = await wireUp.AccountService.DeactivateAccountAsync(999);

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public async Task Then_CallsRepositoryDeactivate()
    {
        // Arrange
        var wireUp = new WireUp();
        wireUp.Repository.DeactivateAsync(Arg.Any<int>()).Returns(true);

        // Act
        await wireUp.AccountService.DeactivateAccountAsync(1);

        // Assert
        await wireUp.Repository.Received(1).DeactivateAsync(1);
    }
}
