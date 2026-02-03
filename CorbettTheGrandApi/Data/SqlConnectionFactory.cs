using Microsoft.Data.SqlClient;

namespace CorbettTheGrandApi.Data
{
    public class SqlConnectionFactory<T> : ISqlConnectionFactory<T>
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found.");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }

}
