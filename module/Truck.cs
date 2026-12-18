namespace DeliveryApp
{
    public class Truck : Transport
    {
        public Truck(string name, double maxWeightKg = 2000)
            : base(name, maxWeightKg)
        {
        }

        public override decimal CalculateCost(Order order)
        {
            return 200m + 15m * (decimal)order.DistanceKm + 0.5m * (decimal)order.WeightKg;
        }
    }
}
