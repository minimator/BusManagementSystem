using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;

namespace BusManagement.DAL
{
    public static class DbConnection
    {
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(
                "server=localhost;user id=root;password=#(h,925Im[5P;database=bus_management;");
        }
    }
}
