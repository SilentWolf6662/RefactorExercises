namespace RefactorExercise1.Validation
{
    public class OrderValidator : IOrderValidator
    {
        public void Validate(Order order)
        {
            if (order is null) throw new ArgumentNullException(nameof(order));
            if (order.Amount <= 0) throw new ArgumentException("Order amount must be greater than zero.", nameof(order.Amount));
            if (string.IsNullOrWhiteSpace(order.CustomerEmail)) throw new ArgumentException("Customer email is required.", nameof(order.CustomerEmail));
        }
    }
}