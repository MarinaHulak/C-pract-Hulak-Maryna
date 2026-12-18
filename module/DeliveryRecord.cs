using System;

namespace DeliveryApp
{
    public class DeliveryRecord
    {
        public Order Order { get; }
        public Transport Transport { get; }
        public decimal Cost { get; }
        public string PaymentMethod { get; }
        public DateTime DeliveredAt { get; }

        public DeliveryRecord(Order order, Transport transport, decimal cost, string paymentMethod)
        {
            Order = order;
            Transport = transport;
            Cost = cost;
            PaymentMethod = paymentMethod;
            DeliveredAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Order} | Transport: {Transport.Name} | Cost: {Cost:F2} UAH | Payment: {PaymentMethod} | {DeliveredAt:HH:mm:ss}";
        }
    }
}
