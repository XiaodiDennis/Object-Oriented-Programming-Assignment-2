using System;
using System.Collections.Generic;

namespace PaymentSystem
{
    // Exercise 2: Payment System
    public class Payment
    {
        public decimal Amount { get; set; }

        public Payment(decimal amount)
        {
            Amount = amount;
        }

        // Dynamic polymorphism (virtual + override)
        public virtual void ProcessPayment()
        {
            Console.WriteLine($"[Payment.ProcessPayment] Processing a generic payment of {Amount:C}.");
        }

        // Static polymorphism (overload by signature)
        public void ProcessPayment(string currency)
        {
            Console.WriteLine($"[Payment.ProcessPayment(string)] Processing {Amount} {currency} (generic).");
        }
    }

    public class CreditCardPayment : Payment
    {
        public string CardNumber { get; set; }

        public CreditCardPayment(decimal amount, string cardNumber) : base(amount)
        {
            CardNumber = cardNumber;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"[CreditCardPayment.ProcessPayment] Charging {Amount:C} to card **** {Last4()}.");
        }

        // Overload: currency + 3DS flag to show static polymorphism in derived type
        public void ProcessPayment(string currency, bool use3DS)
        {
            Console.WriteLine($"[CreditCardPayment.ProcessPayment(string,bool)] Charging {Amount} {currency} to **** {Last4()} (3DS={use3DS}).");
        }

        private string Last4() => CardNumber.Length >= 4 ? CardNumber[^4..] : "????";
    }

    public class PayPalPayment : Payment
    {
        public string Email { get; set; }

        public PayPalPayment(decimal amount, string email) : base(amount)
        {
            Email = email;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"[PayPalPayment.ProcessPayment] Sending PayPal charge {Amount:C} to {Email}.");
        }

        // Overload: include note to demonstrate static polymorphism
        public void ProcessPayment(string currency, string note)
        {
            Console.WriteLine($"[PayPalPayment.ProcessPayment(string,string)] Charging {Amount} {currency} to {Email}. Note: {note}");
        }
    }

    public class CashPayment : Payment
    {
        public CashPayment(decimal amount) : base(amount) { }

        public override void ProcessPayment()
        {
            Console.WriteLine($"[CashPayment.ProcessPayment] Accepting cash payment of {Amount:C} at the counter.");
        }

        // Overload: include received-by user
        public void ProcessPayment(string currency, string receivedBy, DateTime receivedAt)
        {
            Console.WriteLine($"[CashPayment.ProcessPayment(string,string,DateTime)] Received {Amount} {currency} by {receivedBy} at {receivedAt:yyyy-MM-dd HH:mm}.");
        }
    }

    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Exercise 2: Payment System ===");

            // Dynamic polymorphism via base references
            var payments = new List<Payment>
            {
                new CreditCardPayment(199.99m, "4111111111111111"),
                new PayPalPayment(49.50m, "user@example.com"),
                new CashPayment(20.00m)
            };

            Console.WriteLine("-- Dynamic Polymorphism Demo (virtual/override using base references) --");
            foreach (Payment p in payments)
            {
                p.ProcessPayment(); // calls the overridden version at runtime
            }

            Console.WriteLine("-- Static Polymorphism Demo (overloading on concrete types) --");
            // Call overloaded versions on concrete variables to show compile-time overload resolution
            var cc = (CreditCardPayment)payments[0];
            var pp = (PayPalPayment)payments[1];
            var cash = (CashPayment)payments[2];

            cc.ProcessPayment("USD", use3DS: true);
            pp.ProcessPayment("EUR", "Digital goods - no refund");
            cash.ProcessPayment("UAH", "Cashier#12", DateTime.Now);

            // Also show base overload
            Console.WriteLine("-- Base Overload Demo on derived instances (resolves to base overload) --");
            cc.ProcessPayment("USD");   // calls Payment.ProcessPayment(string)
            pp.ProcessPayment("EUR");   // calls Payment.ProcessPayment(string)
            cash.ProcessPayment("UAH"); // calls Payment.ProcessPayment(string)

            Console.WriteLine("=== End of Exercise 2 ===");
        }
    }
}
