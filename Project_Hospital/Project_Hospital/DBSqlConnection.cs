using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Project_Hospital
{
    internal class DBSqlConnection
    {
        public SqlConnection connection()
        {
            SqlConnection connect = new SqlConnection("Data Source=DESKTOP-RIL0VMV\\SQLEXPRESS;Initial Catalog=HastaneYonetimVeRandevuSistemi;Integrated Security=True;TrustServerCertificate=True");
            connect.Open();
            return connect;
        }
    }
}
