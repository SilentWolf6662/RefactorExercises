namespace RefactorExercise1.Payment
{
    public class PaymentRouter : IPaymentRouter
    {
        private readonly IEnumerable<IPaymentService> Services;

        public PaymentRouter(IEnumerable<IPaymentService> services)
        {
            // DI container guarantees non-null
            Services = services
                .OrderBy(s => s.Priority)
                .ToList();
        }

        public void ProcessPayment(Order order)
        {
            foreach (IPaymentService service in Services)
            {
                if (service.CanHandle(order))
                {
                    service.Charge(order);
                    return;
                }
            }

            throw new InvalidOperationException("No payment service available for this order.");
        }
    }
}