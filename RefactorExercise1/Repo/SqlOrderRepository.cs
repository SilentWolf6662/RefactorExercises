namespace RefactorExercise1.Repo
{
    public class SqlOrderRepository : IOrderRepository
    {
        private readonly string ConnectionString;

        public SqlOrderRepository(string connectionString)
        {
            ConnectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public void Save(Order order)
        {
            if (order is null) throw new ArgumentNullException(nameof(order));

            // Udkommenteret (For at undgå build fejl vedr. mangelende NuGet pakke System.Data.SqlClient), men ellers korrekt SQL Server database implementerings kode
            /*using SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();

            using SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Orders (Id, Amount, CustomerEmail) VALUES (@Id, @Amount, @CustomerEmail)";
            cmd.Parameters.AddWithValue("@Id", order.Id);
            cmd.Parameters.AddWithValue("@Amount", order.Amount);
            cmd.Parameters.AddWithValue("@CustomerEmail", order.CustomerEmail);

            cmd.ExecuteNonQuery();*/
        }
    }
}