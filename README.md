# Decoupled Domain Validation (The Rule Pattern) in .NET

This repository demonstrates how to decouple validation constraints and business rules from domain entities using a clean, composite Rule pattern in .NET 10. 

By pulling validations out of domain models, you can achieve strict adherence to the **Single Responsibility Principle (SRP)**, enforce **Dependency Inversion (DI)** across boundaries, and keep your domain models focused entirely on state transitions.

---

## The Problem: Bloated Domain Entities

In standard domain-driven design (DDD), domain entity constructors often get bloated with validation checks:
* Null and empty checks
* Format parsing (e.g., regex email verification)
* Length and boundary checks
* Session-state and permission queries (leaking infrastructure concerns)

This results in entities carrying two jobs: managing their state and coordinating verification logic. It also makes isolated unit testing difficult because you cannot test a single rule without instantiating the entire object graph.

---

## The Solution: The Rule Pattern

Instead of embedding checks in constructor body `if-statements`, each validation rule is encapsulated as a standalone class inheriting from a base `Rule` abstraction.

### 1. The Core Abstraction

```csharp
public abstract class Rule
{
    public abstract bool IsBroken();
    public abstract string ErrorMessage { get; }
}
```

And a lightweight runner (`RuleEngine`) to check them sequentially and fail-fast on the first broken check:

```csharp
public static class RuleEngine
{
    public static string? GetFirstError(params Rule[] rules)
    {
        var brokenRule = rules.FirstOrDefault(r => r.IsBroken());
        return brokenRule?.ErrorMessage;
    }
}
```

### 2. Pure Domain Rules
Domain rules check internal state or values passed during request instantiation. They are entirely self-contained and run in memory:

```csharp
public class EmailFormatRule(string email) : Rule
{
    public override bool IsBroken() => !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    public override string ErrorMessage => "The provided email format is invalid.";
}
```

### 3. Context-Dependent/Application Rules
When a validation requires outside info (e.g. checking authentication state), the rule sits in the application layer. Dependencies are injected directly into the rule class:

```csharp
public class MustBeAuthenticatedRule(ICurrentUser currentUser) : Rule
{
    public override bool IsBroken() => !currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(currentUser.UserId);
    public override string ErrorMessage => "User must be authenticated to perform this action.";
}
```

### 4. Running the Rules inside a Handler/Use Case
Expected validation failures are returned as **data** using the `Result` pattern instead of throwing expensive system exceptions.

```csharp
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
        return Result<User>.Success(user);
    }
}
```

---

## Architectural Benefits

1. **Single Responsibility (SRP)**: Entities handle state; rules handle constraints.
2. **Open-Closed Principle (OCP)**: Adding a validation constraint requires writing a new rule class. Existing handler pipelines or other rules are never modified.
3. **Dependency Inversion**: Session or database dependencies are injected into the specific rules that require them, rather than domain constructors.
4. **Isolated Testability**: Each rule can be verified in unit tests in a few lines of code without mocking entities or complex graphs.
5. **No Validation Exceptions**: expected rule failures are resolved as standard flow-control data.

---

## Getting Started

### Project Structure
* `src/RulePattern.Domain`: Contains domain models, `Rule` base abstractions, and pure rules.
* `src/RulePattern.Application`: Contains business use cases and infrastructure-aware rules.
* `tests/RulePattern.UnitTests`: Clean unit testing examples.

### Running Unit Tests
To run all tests, execute the following command from the repository root:

```bash
dotnet test
```
