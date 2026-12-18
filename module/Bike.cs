namespace DeliveryApp
{
    public class Bike : Transport
    {
        public double MaxDistanceKm { get; }

        public Bike(string name, double maxWeightKg = 10, double maxDistanceKm = 10)
            : base(name, maxWeightKg)
        {
            MaxDistanceKm = maxDistanceKm;
        }

        public override decimal CalculateCost(Order order)
        {
            return 20m + 5m * (decimal)order.DistanceKm;
        }

        public override bool CanTake(Order order)
        {
            return base.CanTake(order) && order.DistanceKm <= MaxDistanceKm;
        }
    }
}
