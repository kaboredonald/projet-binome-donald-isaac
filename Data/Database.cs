
using Microsoft.Data.SqlClient;

namespace BiblioGest.Data
{
    public static class Database
    {
        private static readonly string connectionString =
            "Data Source=localhost;" +
            "Initial Catalog=BiblioGestDB;" +
            "Integrated Security=True;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
