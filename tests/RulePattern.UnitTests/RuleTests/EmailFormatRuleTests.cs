using Xunit;
using RulePattern.Domain.Rules;

namespace RulePattern.UnitTests.RuleTests;

public class EmailFormatRuleTests
{
    [Theory]
    [InlineData("valid@example.com")]
    [InlineData("user.name+tag@domain.co.uk")]
    public void IsBroken_ShouldReturnFalse_WhenEmailIsValid(string email)
    {
        // Arrange
        var rule = new EmailFormatRule(email);

        // Act
        var result = rule.IsBroken();

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("plainaddress")]
    [InlineData("@missingusername.com")]
    [InlineData("username@.com")]
    public void IsBroken_ShouldReturnTrue_WhenEmailIsInvalid(string email)
    {
        // Arrange
        var rule = new EmailFormatRule(email);

        // Act
        var result = rule.IsBroken();

        // Assert
        Assert.True(result);
    }
}
