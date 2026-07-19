using System;
using Xunit;
using RulePattern.Application.Features.Users;
using RulePattern.Application.Interfaces;
using RulePattern.Domain.Entities;

namespace RulePattern.UnitTests.EntityTests;

public class UserTests
{
    private class FakeCurrentUser(bool isAuthenticated, string? userId) : ICurrentUser
    {
        public bool IsAuthenticated => isAuthenticated;
        public string? UserId => userId;
    }

    [Fact]
    public void UserConstructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Alice";
        var email = "alice@example.com";

        // Act
        var user = new User(id, name, email);

        // Assert
        Assert.Equal(id, user.Id);
        Assert.Equal(name, user.Name);
        Assert.Equal(email, user.Email);
        Assert.True(user.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void UpdateProfile_ShouldChangeName()
    {
        // Arrange
        var user = new User(Guid.NewGuid(), "Alice", "alice@example.com");

        // Act
        user.UpdateProfile("Bob");

        // Assert
        Assert.Equal("Bob", user.Name);
    }

    [Fact]
    public void RegisterUserUseCase_ShouldReturnFailure_WhenUserIsNotAuthenticated()
    {
        // Arrange
        var unauthenticatedUser = new FakeCurrentUser(false, null);
        var useCase = new RegisterUserUseCase(unauthenticatedUser);
        var request = new RegisterUserRequest("alice@example.com", "Alice");

        // Act
        var result = useCase.Execute(request);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("User must be authenticated to perform this action.", result.Error);
    }

    [Fact]
    public void RegisterUserUseCase_ShouldReturnFailure_WhenEmailIsInvalid()
    {
        // Arrange
        var authenticatedUser = new FakeCurrentUser(true, "user-123");
        var useCase = new RegisterUserUseCase(authenticatedUser);
        var request = new RegisterUserRequest("invalid-email", "Alice");

        // Act
        var result = useCase.Execute(request);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("The provided email format is invalid.", result.Error);
    }

    [Fact]
    public void RegisterUserUseCase_ShouldCreateUser_WhenAllRulesAreSatisfied()
    {
        // Arrange
        var authenticatedUser = new FakeCurrentUser(true, "user-123");
        var useCase = new RegisterUserUseCase(authenticatedUser);
        var request = new RegisterUserRequest("alice@example.com", "Alice");

        // Act
        var result = useCase.Execute(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("Alice", result.Value.Name);
        Assert.Equal("alice@example.com", result.Value.Email);
    }
}
