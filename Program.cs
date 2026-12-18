using System;

namespace DeliveryApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryService service = new DeliveryService();

            Console.WriteLine("=== Creating Transport ===");
            Transport bike = new Bike("Bike #1", maxWeightKg: 10, maxDistanceKm: 10);
            Transport car = new Car("Car #1", maxWeightKg: 100);
            Transport truck = new Truck("Truck #1", maxWeightKg: 2000);

            service.AddTransport(bike);
            service.AddTransport(car);
            service.AddTransport(truck);

            Console.WriteLine("\n=== Creating Orders ===");
            Order smallOrder = new Order(101, "Documents and coffee", 2, 5);
            Order farLightOrder = new Order(102, "Flowers", 3, 15);
            Order mediumOrder = new Order(103, "Electronics parcel", 25, 12);
            Order heavyOrder = new Order(104, "Furniture", 450, 30);
            Order oversizedOrder = new Order(105, "Concrete slabs", 5000, 10);

            service.CreateOrder(smallOrder);
            service.CreateOrder(farLightOrder);
            service.CreateOrder(mediumOrder);
            service.CreateOrder(heavyOrder);
            service.CreateOrder(oversizedOrder);

            service.ShowDeliveryOptions(smallOrder);
            service.ShowDeliveryOptions(farLightOrder);
            service.ShowDeliveryOptions(mediumOrder);
            service.ShowDeliveryOptions(heavyOrder);
            service.ShowDeliveryOptions(oversizedOrder);

            Console.WriteLine("\n=== Assigning Orders ===");
            service.AssignOrder(smallOrder, bike);
            service.AssignOrder(farLightOrder, bike);
            service.AssignOrder(mediumOrder, car);
            service.AssignOrder(farLightOrder, car);
            service.AssignOrder(heavyOrder, truck);
            service.AssignOrder(oversizedOrder, truck);

            service.ShowActiveOrders();

            IPayment cardPayment = new CardPayment();
            IPayment cashPayment = new CashPayment();

            Console.WriteLine("\n=== Delivering Orders ===");
            service.DeliverOrder(smallOrder, cardPayment);
            service.DeliverOrder(mediumOrder, cashPayment);
            service.DeliverOrder(oversizedOrder, cardPayment);

            Console.WriteLine("\n=== Reassigning After Release ===");
            service.AssignOrder(farLightOrder, bike);
            service.AssignOrder(farLightOrder, car);

            service.ShowActiveOrders();
            service.ShowHistory();
        }
    }
}
