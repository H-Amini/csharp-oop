[راهنمای فارسی](README.fa.md)

# Object-Oriented Programming in C# (Practical Examples)

This repository explains the four core OOP concepts through small, practical C# examples (refunds, session expiry, audit logs, invoices, etc.).  
The goal is not just to define the terms, but to show **where they help in real backend code**.

## What you'll learn

- How **Encapsulation** protects business rules and object state
- How **Abstraction** exposes the right contract for a use case
- When **Inheritance** is a good fit (and when it is risky)
- How **Polymorphism** removes `if/else` branching by behavior
- How OOP connects to practical design choices like **Dependency Injection** and **Composition**

## Repository structure

- `Encapsulation.cs` — state + rules kept together
- `Abstraction.cs` — focusing on what the caller needs
- `Inheritance.cs` — specialized type extending a general type
- `Polymorphism.cs` — same request, different implementations
- `Tests.cs` — runnable examples / assertions (xUnit)
- `Examples.Tests.csproj` — test project
- `README.fa.md` — Persian guide

## Run the examples

With the .NET 10 SDK installed:

```sh
dotnet test
```

You can also open the `.cs` files and read them in the same order as the concepts below.

## Core concepts

[Encapsulation](#topic-encapsulation) · [Abstraction](#topic-abstraction) · [Inheritance](#topic-inheritance) · [Polymorphism](#topic-polymorphism)

<a name="topic-encapsulation"></a>

### Encapsulation

Encapsulation keeps an object’s state together with the rules governing how it can change. Other parts of a system request an action, and the object decides whether that action is valid.

**Where does it help?** A wallet accepts a credit only after a valid deposit. A warehouse refuses reservations beyond available stock. Keeping that rule with the inventory gives the storefront, mobile app and support desk the same answer.

<a name="topic-abstraction"></a>

### Abstraction

Abstraction selects the properties and operations that matter for a particular purpose. A shopper, for instance, understands a payment through its amount, outcome and reference number.

**Where does it help?** A store that accepts several payment providers needs a common meaning for success. Bank protocols can stay hidden, but the distinction between a pending payment and a confirmed one matters for shipping and belongs in the abstraction.

<a name="topic-inheritance"></a>

### Inheritance

Inheritance describes a specialized type in terms of a more general one. The specialized type inherits behavior and must honor the promises of the general type.

**Where does it help?** An online meeting is a calendar event with a joining link. It still has a start and end time and belongs in the same scheduling process. A useful question is whether every operation that accepts an event can also accept the meeting.

<a name="topic-polymorphism"></a>

### Polymorphism

Polymorphism lets several types respond to the same request in their own ways. The meaning of the request and the guarantees about the result stay consistent.

**Where does it help?** A city courier may price delivery by distance while a postal service uses parcel weight. A checkout can request a shipping quote from each and compare the results without knowing either pricing formula.

## Distinguishing the concepts

**Encapsulation and abstraction** — Encapsulation governs how state can change. Abstraction determines what someone needs to know to make a decision.

**Inheritance and polymorphism** — Inheritance describes a relationship between general and specialized types. Polymorphism describes different responses to a shared request and can work without a shared base class.

## Practical object-oriented design

### Dependency Injection (DI)

With dependency injection, an object receives the services it needs from outside. An order service can receive a message sender when it is created. In production the sender can deliver an SMS, while in a test it can record the message. The [Dependency Inversion Principle (DIP)](https://github.com/H-Amini/csharp-solid/blob/main/README.md#topic-dependencyinversion) guides the order service toward a delivery contract. DI supplies an implementation of that contract.

### Composition

With composition, an object delegates parts of its work to collaborators. A checkout can delegate tax calculation and shipping selection to independent components. When tax rules vary by country and shipping rules vary by weight, each component can be replaced and tested independently. Inheritance fits when the specialized type can honor all the promises of the general type.

## Suggested learning path

1. Read **Encapsulation** and run the tests
2. Compare **Abstraction** vs Encapsulation
3. Study **Inheritance** and check the "is-a" contract carefully
4. Finish with **Polymorphism** and see how it simplifies callers

---

[The five SOLID principles](https://github.com/H-Amini/csharp-solid) · [Software design patterns](https://github.com/H-Amini/csharp-design-patterns)
