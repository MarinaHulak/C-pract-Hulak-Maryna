namespace DeliveryApp
{
    public class Order
    {
        public int Number { get; }
        public string Description { get; }
        public double WeightKg { get; }
        public double DistanceKm { get; }

        public Order(int number, string description, double weightKg, double distanceKm)
        {
            Number = number;
            Description = description;
            WeightKg = weightKg;
            DistanceKm = distanceKm;
        }

        public override string ToString()
        {
            return $"Order #{Number} ({Description}) — {WeightKg} kg, {DistanceKm} km";
        }
    }
}
