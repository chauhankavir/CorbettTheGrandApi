using Microsoft.Data.SqlClient;

namespace CorbettTheGrandApi.Data
{
    public interface ISqlConnectionFactory<T>
    {
        SqlConnection CreateConnection();
    }

}
