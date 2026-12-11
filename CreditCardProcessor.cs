using System;

namespace PaymentProcessingSystem
{
    class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing Credit Card payment of ₹{Amount}...");
            Console.WriteLine("Credit Card authorization successful.");
        }
    }
}