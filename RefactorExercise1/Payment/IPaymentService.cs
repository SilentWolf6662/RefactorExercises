namespace RefactorExercise1.Payment
{
    // Payments are routed dynamically because business rules change
    // faster than release cycles (e.g. new providers, fallback rules).
    public interface IPaymentService
    {
        int Priority { get; }
        bool CanHandle(Order order);
        void Charge(Order order);
    }
}