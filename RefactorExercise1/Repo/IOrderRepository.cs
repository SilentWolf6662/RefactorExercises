namespace RefactorExercise1.Repo
{
    // Persistence responsibility extracted
    public interface IOrderRepository
    {
        void Save(Order order);
    }
}