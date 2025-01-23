using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcceessLayer
{
    public class DatabaseConnection
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi524069_luxeglow;User Id=dbi524069_luxeglow;Password=luxeglow;TrustServerCertificate=True;";
        public SqlConnection GetConnection()
        {
            try
            {
                SqlConnection connection = new SqlConnection(connectionString);

                connection.Open();
                connection.Close();

                return new SqlConnection(connectionString);
            }
            catch (SqlException ex)
            {
                throw new Exception("Unable to connect to the database server. Please check your network connection", ex);
            }

        }

    }
}
