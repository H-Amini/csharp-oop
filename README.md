# Object-oriented C#

[راهنمای فارسی](README.fa.md) · [Tests](Tests.cs)

How do you keep a refund valid when three different clients call the same API? Start with the object that owns the balance, then explore how the caller can work with different implementations.

Each sample is a standalone .NET 10 file-based app. Run these commands in the repository root with the .NET 10 SDK. Only the test suite requires NuGet packages.

```sh
dotnet run -p:PublishAot=false --file Encapsulation.cs
dotnet test Examples.Tests.csproj
```

### Reading the example

- **Encapsulation vs. abstraction** — `Payment` protects a balance. `TimeProvider` hides the source of the clock. One limits mutation, the other limits what a caller needs to know.
- **Inheritance vs. polymorphism** — audit entries reuse the same implementation of `Format`. Invoice lines share a contract without sharing a base class. Use a base class only when its rules hold for all derived types.

## Examples

[Encapsulation](#encapsulation) · [Abstraction](#abstraction) · [Inheritance](#inheritance) · [Polymorphism](#polymorphism)

### Encapsulation

A refund must never exceed the unreturned balance. Only Refund can change Remaining, so the rule applies to every caller. Test a failed second refund and check that the first one still stands.

[Encapsulation.cs](Encapsulation.cs) · `dotnet run -p:PublishAot=false --file Encapsulation.cs` → `Remaining: 65`

### Abstraction

A session needs the current instant. TimeProvider hides how time is obtained. Change the fixed clock in the test to check the exact expiry boundary without sleeping.

[Abstraction.cs](Abstraction.cs) · `dotnet run -p:PublishAot=false --file Abstraction.cs` → `Active: False`

### Inheritance

Both kinds of audit entry need an actor and a stable log layout. The base type owns that layout. Subclasses supply only the action. Add a role change event and keep its prefix consistent.

[Inheritance.cs](Inheritance.cs) · `dotnet run -p:PublishAot=false --file Inheritance.cs` → `sara | refunded P42`

### Polymorphism

An invoice can include a subscription and metered usage. Each charge calculates its own amount. Add a free trial charge without modifying the invoice loop.

[Polymorphism.cs](Polymorphism.cs) · `dotnet run -p:PublishAot=false --file Polymorphism.cs` → `Total: 38`

---

[SOLID in C#](https://github.com/H-Amini/csharp-solid) · [Design patterns in C#](https://github.com/H-Amini/csharp-design-patterns)
