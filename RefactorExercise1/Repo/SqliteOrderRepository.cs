namespace RefactorExercise1.Repo
{
    public class SqliteOrderRepository : IOrderRepository
    {
        private readonly string DatabaseFilePath;
        public SqliteOrderRepository(string databaseFilePath)
        {
            DatabaseFilePath = databaseFilePath ?? throw new ArgumentNullException(nameof(databaseFilePath));
        }
        public void Save(Order order)
        {
            if (order is null) throw new ArgumentNullException(nameof(order));
            // Udkommenteret (For at undgå build fejl vedr. mangelende NuGet pakke Microsoft.Data.Sqlite), men ellers korrekt SQLite database indsættelses kode 
            /*using SqliteConnection connection = new SqliteConnection($"Data Source={DatabaseFilePath}");
            connection.Open();
            using SqliteCommand cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Orders (Id, Amount, CustomerEmail) VALUES (@Id, @Amount, @CustomerEmail)";
            cmd.Parameters.AddWithValue("@Id", order.Id);
            cmd.Parameters.AddWithValue("@Amount", order.Amount);
            cmd.Parameters.AddWithValue("@CustomerEmail", order.CustomerEmail);
            cmd.ExecuteNonQuery();*/
        }
    }
}