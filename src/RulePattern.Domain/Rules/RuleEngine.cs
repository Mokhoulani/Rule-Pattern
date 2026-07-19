using System.Linq;

namespace RulePattern.Domain.Rules;

public static class RuleEngine
{
    public static string? GetFirstError(params Rule[] rules)
    {
        var brokenRule = rules.FirstOrDefault(r => r.IsBroken());
        return brokenRule?.ErrorMessage;
    }
}
