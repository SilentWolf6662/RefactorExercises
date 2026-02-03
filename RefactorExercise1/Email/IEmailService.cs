namespace RefactorExercise1.Email
{
    // Email responsibility extracted
    public interface IEmailService
    {
        void SendConfirmation(Order order);
    }
}