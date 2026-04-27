using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketsProject
{
    public static class Database
    {
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection("Server=192.168.0.10;Port=3306;UserId=appuser;Password=1234;Database=Tickets_db");
        }
    }
}
