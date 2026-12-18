using System;
using System.Collections.Generic;

namespace DeliveryApp
{
    public class DeliveryService
    {
        private readonly List<Transport> _transports = new();
        private readonly List<Order> _orders = new();
        private readonly Dictionary<Order, Transport> _activeDeliveries = new();
        private readonly List<DeliveryRecord> _history = new();

        public void AddTransport(Transport transport)
        {
            _transports.Add(transport);
            Console.WriteLine($"Added transport: {transport}");
        }

        public void CreateOrder(Order order)
        {
            _orders.Add(order);
            Console.WriteLine($"Created: {order}");
        }

        public void ShowDeliveryOptions(Order order)
        {
            Console.WriteLine($"\n--- Delivery cost for {order} ---");
            bool foundAny = false;

            foreach (var transport in _transports)
            {
                if (transport.CanTake(order))
                {
                    decimal cost = transport.CalculateCost(order);
                    string status = transport.IsAvailable ? "available" : "busy";
                    Console.WriteLine($"- {transport.Name} ({status}): {cost:F2} UAH");
                    foundAny = true;
                }
            }

            if (!foundAny)
            {
                Console.WriteLine("No transport can take this order (limits exceeded).");
            }
        }

        public bool AssignOrder(Order order, Transport transport)
        {
            if (!_orders.Contains(order))
            {
                Console.WriteLine($"[Error] Order #{order.Number} was not found in the system.");
                return false;
            }

            if (_activeDeliveries.ContainsKey(order))
            {
                Console.WriteLine($"[Error] Order #{order.Number} is already assigned to a transport.");
                return false;
            }

            if (!transport.IsAvailable)
            {
                Console.WriteLine($"[Denied] {transport.Name} is currently busy and cannot take order #{order.Number}.");
                return false;
            }

            if (!transport.CanTake(order))
            {
                Console.WriteLine($"[Denied] {transport.Name} cannot take order #{order.Number} (weight or distance limit exceeded).");
                return false;
            }

            _activeDeliveries[order] = transport;
            transport.SetBusy();
            Console.WriteLine($"[Success] Order #{order.Number} assigned to {transport.Name}.");
            return true;
        }

        public bool DeliverOrder(Order order, IPayment payment)
        {
            if (!_activeDeliveries.TryGetValue(order, out var transport))
            {
                Console.WriteLine($"[Error] Order #{order.Number} is not active and cannot be delivered.");
                return false;
            }

            decimal cost = transport.CalculateCost(order);
            Console.WriteLine($"\nDelivering order #{order.Number} using {transport.Name}:");
            payment.Pay(cost);

            _activeDeliveries.Remove(order);
            _orders.Remove(order);
            transport.SetFree();

            _history.Add(new DeliveryRecord(order, transport, cost, payment.MethodName));
            Console.WriteLine($"[Done] Order #{order.Number} delivered. {transport.Name} is now available.");
            return true;
        }

        public void ShowActiveOrders()
        {
            Console.WriteLine("\n=== Active Orders ===");
            if (_activeDeliveries.Count == 0)
            {
                Console.WriteLine("No active orders.");
                return;
            }

            foreach (var pair in _activeDeliveries)
            {
                Console.WriteLine($"- {pair.Key} -> {pair.Value.Name} ({pair.Value.CalculateCost(pair.Key):F2} UAH)");
            }
        }

        public void ShowHistory()
        {
            Console.WriteLine("\n=== Delivery History ===");
            if (_history.Count == 0)
            {
                Console.WriteLine("Delivery history is empty.");
                return;
            }

            foreach (var record in _history)
            {
                Console.WriteLine($"- {record}");
            }
        }
    }
}
