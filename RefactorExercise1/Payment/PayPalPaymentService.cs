namespace RefactorExercise1.Payment
{
    public class PayPalPaymentService : IPaymentService
    {
        public int Priority => 1;
        public bool CanHandle(Order order) => order.Amount > 1000m;

        public void Charge(Order order)
        {
            // Integrate with PayPal API here
            Console.WriteLine($"Charging {order.Amount:C} via PayPal for order {order.Id}");
        }
    }
}