namespace RefactorExercise1.Payment
{
    public class CreditCardPaymentService : IPaymentService
    {
        public int Priority => 2;
        public bool CanHandle(Order order) => order.Amount <= 1000m;

        public void Charge(Order order)
        {
            // Integrate with credit card processor here
            Console.WriteLine($"Charging {order.Amount:C} via CreditCard for order {order.Id}");
        }
    }
}