namespace DeliveryApp
{
    public abstract class Transport
    {
        public string Name { get; }
        public double MaxWeightKg { get; }
        public bool IsAvailable { get; private set; } = true;

        protected Transport(string name, double maxWeightKg)
        {
            Name = name;
            MaxWeightKg = maxWeightKg;
        }

        public abstract decimal CalculateCost(Order order);

        public virtual bool CanTake(Order order)
        {
            return order.WeightKg <= MaxWeightKg;
        }

        public void SetBusy() => IsAvailable = false;
        public void SetFree() => IsAvailable = true;

        public override string ToString()
        {
            string status = IsAvailable ? "Available" : "Busy";
            return $"{Name} (up to {MaxWeightKg} kg) — {status}";
        }
    }
}
