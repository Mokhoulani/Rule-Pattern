using RulePattern.Application.Interfaces;
using RulePattern.Domain.Rules;

namespace RulePattern.Application.Rules;

public class MustBeAuthenticatedRule(ICurrentUser currentUser) : Rule
{
    public override bool IsBroken() => !currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(currentUser.UserId);
    public override string ErrorMessage => "User must be authenticated to perform this action.";
}
