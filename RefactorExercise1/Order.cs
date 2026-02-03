namespace RefactorExercise1
{
    public class Order
    {
        public int Id { get; private set; }
        public decimal Amount { get; private set; }
        public string CustomerEmail { get; private set; }

        public Order(int id, decimal amount, string customerEmail)
        {
            Id = id;
            Amount = amount;
            CustomerEmail = customerEmail;
        }
    }
}