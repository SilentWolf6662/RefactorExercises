namespace RefactorExercise1.Repo
{
    public class ConsoleOrderRepositiory : IOrderRepository
    {
        public ConsoleOrderRepositiory()
        {
            
        }
        public void Save(Order order)
        {
            Console.WriteLine($"Order saved: {order.Id}");
        }
    }
}
