using Xunit;
using RulePattern.Application.Interfaces;
using RulePattern.Application.Rules;

namespace RulePattern.UnitTests.RuleTests;

public class MustBeAuthenticatedRuleTests
{
    private class FakeCurrentUser(bool isAuthenticated, string? userId) : ICurrentUser
    {
        public bool IsAuthenticated => isAuthenticated;
        public string? UserId => userId;
    }

    [Fact]
    public void IsBroken_ShouldReturnFalse_WhenUserIsAuthenticated()
    {
        // Arrange
        var fakeUser = new FakeCurrentUser(true, "user-123");
        var rule = new MustBeAuthenticatedRule(fakeUser);

        // Act
        var result = rule.IsBroken();

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(false, "user-123")]
    [InlineData(true, null)]
    [InlineData(true, "")]
    public void IsBroken_ShouldReturnTrue_WhenUserIsNotAuthenticatedOrUserIdIsEmpty(bool isAuthenticated, string? userId)
    {
        // Arrange
        var fakeUser = new FakeCurrentUser(isAuthenticated, userId);
        var rule = new MustBeAuthenticatedRule(fakeUser);

        // Act
        var result = rule.IsBroken();

        // Assert
        Assert.True(result);
    }
}
