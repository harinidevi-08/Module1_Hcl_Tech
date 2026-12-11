using System;

namespace PaymentProcessingSystem
{
    class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing PayPal payment of ₹{Amount}...");
            Console.WriteLine("PayPal login verification successful.");
        }
    }
}