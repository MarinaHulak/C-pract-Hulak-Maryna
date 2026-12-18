namespace DeliveryApp
{
    public class Car : Transport
    {
        public Car(string name, double maxWeightKg = 100)
            : base(name, maxWeightKg)
        {
        }

        public override decimal CalculateCost(Order order)
        {
            return 50m + 8m * (decimal)order.DistanceKm + 1m * (decimal)order.WeightKg;
        }
    }
}
