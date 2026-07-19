using System;
using RulePattern.Application.Interfaces;
using RulePattern.Application.Rules;
using RulePattern.Domain.Common;
using RulePattern.Domain.Entities;
using RulePattern.Domain.Rules;

namespace RulePattern.Application.Features.Users;

public record RegisterUserRequest(string Email, string Name);

public class RegisterUserUseCase(ICurrentUser currentUser)
{
    public Result<User> Execute(RegisterUserRequest request)
    {
        var error = RuleEngine.GetFirstError(
            new MustBeAuthenticatedRule(currentUser),
            new EmailFormatRule(request.Email)
        );

        if (error != null)
        {
            return Result<User>.Failure(error);
        }

        var user = new User(Guid.NewGuid(), request.Name, request.Email);
        
        // In a real application, you would persist the user here via a repository interface.
        
        return Result<User>.Success(user);
    }
}
