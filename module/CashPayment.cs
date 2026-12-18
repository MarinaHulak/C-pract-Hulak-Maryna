using System;

namespace DeliveryApp
{
    public class CashPayment : IPayment
    {
        public string MethodName => "Cash";

        public void Pay(decimal amount)
        {
            Console.WriteLine($"[Payment] Received {amount:F2} UAH in cash.");
        }
    }
}
