using RefactorExercise1.Repo;
using RefactorExercise1.Validation;
using RefactorExercise1.Payment;
using RefactorExercise1.Email;

namespace RefactorExercise1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Compose concrete dependencies and run a simple scenario
            OrderValidator validator = new OrderValidator();
            ConsoleOrderRepositiory repository = new ConsoleOrderRepositiory();
            List<IPaymentService> paymentServices = new List<IPaymentService>
            {
                new PayPalPaymentService(),
                new CreditCardPaymentService()
            };
            PaymentRouter paymentRouter = new PaymentRouter(paymentServices);
            ConsoleEmailService emailService = new ConsoleEmailService("shop@company.com");

            OrderProcessor processor = new OrderProcessor(validator, repository, paymentRouter, emailService);

            Order order = new Order(id: 1, amount: 250.00m, customerEmail: "customer@example.com");
            processor.Process(order);

            Console.WriteLine("Order processed.");
        }
    }
}