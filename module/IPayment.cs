namespace DeliveryApp
{
    public interface IPayment
    {
        string MethodName { get; }
        void Pay(decimal amount);
    }
}
