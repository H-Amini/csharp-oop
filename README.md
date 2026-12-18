[راهنمای فارسی](README.fa.md)

# Object-oriented programming

Object-oriented programming models a problem through objects with state and behavior. In a store, an order tracks its status, inventory governs availability, and a shipping method quotes a price. Four concepts help determine where those responsibilities belong.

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

---

[The five SOLID principles](https://github.com/H-Amini/csharp-solid) · [Software design patterns](https://github.com/H-Amini/csharp-design-patterns)
