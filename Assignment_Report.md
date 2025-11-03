# Assignment No.2 Report — Object-Oriented Programming (C# / .NET 9)

Student: Wang Xiaodi
Course: Object-Oriented Programming (Bachelor in Software Engineering, FAM)
Date: 2025-11-03

## Scope
Implement two console programs to demonstrate encapsulation, inheritance, and polymorphism (static overloading and dynamic overriding).

## Exercise 1 — People and Students
- Person: Name (public), Age (protected), Introduce(); initialized via constructor.
- Student : Person: adds Grade (public), Study() prints name, protected age, and grade.
- Why protected? Age should be hidden from external access but available to derived classes—matching the spec.
- Run proof: See terminal sample in README. Output lines clearly show that Student can access the inherited protected member.

## Exercise 2 — Payment System
- Payment: Amount; virtual ProcessPayment(); overloaded ProcessPayment(string currency) for static polymorphism.
- Derived: CreditCardPayment, PayPalPayment, CashPayment each override ProcessPayment() and each adds at least one overload.
- Demonstrations:
  - Dynamic polymorphism: A List<Payment> of mixed instances is iterated using base references; ProcessPayment() dispatches to the appropriate override at runtime.
  - Static polymorphism: Overloaded ProcessPayment(...) methods with differing parameter signatures are invoked on concrete variables; the call is resolved at compile time.
- Run proof: Output tags (e.g., [CreditCardPayment.ProcessPayment]) distinguish which method ran.

## Design Notes
- Target framework: net9.0 with implicit usings and nullable enabled.
- Console output is deterministic and self-explanatory for grading.
- No external dependencies.

## Build & Run
See README.md for exact commands (dotnet run in each project folder).

## Conclusion
Both exercises meet the rubric:
- Encapsulation via protected and properties.
- Inheritance via class hierarchy and constructor chaining.
- Polymorphism via override and overload demonstrations with clear console traces.
