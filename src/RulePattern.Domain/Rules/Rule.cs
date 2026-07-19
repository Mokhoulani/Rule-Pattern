namespace RulePattern.Domain.Rules;

public abstract class Rule
{
    public abstract bool IsBroken();
    public abstract string ErrorMessage { get; }
}
