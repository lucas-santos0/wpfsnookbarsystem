using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wpfsnookbarsystem
{
    internal class ConnectionFactory
    {
        private static string connectionString = "Server=localhost;Database=snookbar;Uid=root;Pwd=1234";

        public static MySqlConnection GetConnection()
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            return connection;

        }
    }
}
