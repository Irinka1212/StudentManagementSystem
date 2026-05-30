using System.Configuration;
using System.Data.SqlClient;

namespace StudentManagementSystem.Database
{
    public class DbConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentManagementDb"]
                .ConnectionString;

            return new SqlConnection(connectionString);
        }
    }
}