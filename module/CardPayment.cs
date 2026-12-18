using System;

namespace DeliveryApp
{
    public class CardPayment : IPayment
    {
        public string MethodName => "Card";

        public void Pay(decimal amount)
        {
            Console.WriteLine($"[Payment] Charged {amount:F2} UAH from bank card.");
        }
    }
}
