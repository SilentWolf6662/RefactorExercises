namespace RefactorExercise1.Email
{
    public class ConsoleEmailService : IEmailService
    {
        private string FromAddress { get; init; }

        public ConsoleEmailService(string fromAddress)
        {
            FromAddress = fromAddress ?? throw new ArgumentNullException(nameof(fromAddress));
        }

        public void SendConfirmation(Order order)
        {
            if (order is null) throw new ArgumentNullException(nameof(order));

            Console.WriteLine($"Order Comfirmation for ordernr. {order.Id} ({order.CustomerEmail}) Thanks for your order! \nFrom: {FromAddress}");
        }
    }
}