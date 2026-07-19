using System.Text.RegularExpressions;

namespace RulePattern.Domain.Rules;

public class EmailFormatRule(string email) : Rule
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$", 
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public override bool IsBroken() => string.IsNullOrWhiteSpace(email) || !EmailRegex.IsMatch(email);
    public override string ErrorMessage => "The provided email format is invalid.";
}
