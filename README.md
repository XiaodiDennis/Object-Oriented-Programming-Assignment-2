# OOP Assignment No.2 — Encapsulation, Inheritance, Polymorphism (C# / .NET 9)

Student: Wang Xiaodi
Course: Object-Oriented Programming (FAM, KPI)
Runtime: .NET 9

This repository contains two independent Console apps:

- PeopleAndStudents — Exercise 1 (Encapsulation + Inheritance)
- PaymentSystem — Exercise 2 (Dynamic + Static Polymorphism)

## How to build & run (local)

Prerequisites: .NET 9 SDK (recommended) or runtime.

```bash
# Exercise 1
cd PeopleAndStudents
dotnet run

# Exercise 2
cd ../PaymentSystem
dotnet run
```

If you only have the .NET 9 runtime and not the SDK, install the SDK to build. Alternatively, you can publish self-contained builds (requires SDK):

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

## Expected output (abridged)

Exercise 1

```
=== Exercise 1: People and Students ===
[Person.Introduce] Name: Alice, Age: 30
[Person.Introduce] Name: Bob, Age: 20
[Student.Study] Bob is studying. Age: 20, Grade: A
=== End of Exercise 1 ===
```

Exercise 2

```
=== Exercise 2: Payment System ===
-- Dynamic Polymorphism Demo (virtual/override using base references) --
[CreditCardPayment.ProcessPayment] Charging $199.99 to card **** 1111.
[PayPalPayment.ProcessPayment] Sending PayPal charge $49.50 to user@example.com.
[CashPayment.ProcessPayment] Accepting cash payment of $20.00 at the counter.
-- Static Polymorphism Demo (overloading on concrete types) --
[CreditCardPayment.ProcessPayment(string,bool)] Charging 199.99 USD to **** 1111 (3DS=True).
[PayPalPayment.ProcessPayment(string,string)] Charging 49.50 EUR to user@example.com. Note: Digital goods - no refund
[CashPayment.ProcessPayment(string,string,DateTime)] Received 20.00 UAH by Cashier#12 at 2025-11-03 20:00.
-- Base Overload Demo on derived instances (resolves to base overload) --
[Payment.ProcessPayment(string)] Processing 199.99 USD (generic).
[Payment.ProcessPayment(string)] Processing 49.50 EUR (generic).
[Payment.ProcessPayment(string)] Processing 20.00 UAH (generic).
=== End of Exercise 2 ===
```

## Assignment report (design & rubric mapping)

Source spec: Programming assignment No.2 — Encapsulation; Inheritance; Polymorphism; Exercises 1 & 2.

### Exercise 1 — People & Students

- Encapsulation: Age is a protected property in Person to hide it from outside world but allow derived access. All fields use properties.
- Inheritance: Student : Person reuses constructor (base(name, age)) and behavior (Introduce()).
- Demonstration: Student.Study() prints Name, protected Age, and Grade. Main constructs Person and Student and calls required methods.
- Edge notes: Student.Introduce() calls base.Introduce() to show reuse; not required but illustrative.

### Exercise 2 — Payment System

- Base class: Payment with Amount, virtual ProcessPayment(), and overloaded ProcessPayment(string currency) (compile-time/static polymorphism).
- Derived classes: CreditCardPayment, PayPalPayment, CashPayment each override ProcessPayment() (runtime/dynamic polymorphism) and add their own overloads:
  - CreditCardPayment.ProcessPayment(string currency, bool use3DS)
  - PayPalPayment.ProcessPayment(string currency, string note)
  - CashPayment.ProcessPayment(string currency, string receivedBy, DateTime receivedAt)
- Demonstration:
  - A List<Payment> of mixed derived instances shows dynamic dispatch via p.ProcessPayment().
  - Calling overloads on concrete variables demonstrates static polymorphism. Calling ProcessPayment("USD") on derived instances resolves to the base overload to emphasize signature-based binding.
- Output clarity: Each method writes a distinct tag so graders can see which implementation ran.

### Testing

- Both console apps target net9.0 with implicit usings and nullable enabled.
- Inputs are hard-coded to produce deterministic output for grading.

## GitHub submission via terminal

Replace the repo URL with your own if different.

```bash
# From the directory containing OOPAssignment2
git init
git remote add origin https://github.com/XiaodiDennis/OOPAssignment2.git
git checkout -b assignment-2
git add .
git commit -m "Assignment 2: Encapsulation, Inheritance, Polymorphism (.NET 9)"
git push -u origin assignment-2
# Optionally merge to main on GitHub or:
git checkout -b main || git checkout main
git merge assignment-2 --no-ff -m "Merge assignment-2"
git push -u origin main
```
