namespace RefactorExercise1.Repo
{
    internal class EFOrderRepositiory : IOrderRepository
    {
        public void Save(Order order)
        {
            // Et real Entity Framework implementation ville indsættes her og ville have en DbContext til at håndtere database operationerne.
            Console.WriteLine($"Order ({order.Id}) have been saved");
        }
    }
}
