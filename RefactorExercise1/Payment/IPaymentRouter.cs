namespace RefactorExercise1.Payment
{
    // Router that selects appropriate IPaymentService (Dependency Inversion + Interface Segregation)
    public interface IPaymentRouter
    {
        void ProcessPayment(Order order);
    }
}