using RefactorExercise1.Email;
using RefactorExercise1.Payment;
using RefactorExercise1.Repo;
using RefactorExercise1.Validation;

namespace RefactorExercise1
{
    // Orchestration only — follows Single Responsibility and depends on abstractions (Dependency Inversion)
    public class OrderProcessor
    {
        private readonly IOrderValidator Validator;
        private readonly IOrderRepository Repository;
        private readonly IPaymentRouter PaymentRouter;
        private readonly IEmailService EmailService;

        public OrderProcessor(IOrderValidator validator, IOrderRepository repository, IPaymentRouter paymentRouter, IEmailService emailService)
        {
            Validator = validator ?? throw new ArgumentNullException(nameof(validator));
            Repository = repository ?? throw new ArgumentNullException(nameof(repository));
            PaymentRouter = paymentRouter ?? throw new ArgumentNullException(nameof(paymentRouter));
            EmailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        }

        public void Process(Order order)
        {
            Validator.Validate(order);

            Repository.Save(order);

            PaymentRouter.ProcessPayment(order);

            EmailService.SendConfirmation(order);
        }
    }
}