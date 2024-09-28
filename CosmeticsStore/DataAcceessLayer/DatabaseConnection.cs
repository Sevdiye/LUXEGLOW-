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
            return new SqlConnection(connectionString);
        }

    }
}
