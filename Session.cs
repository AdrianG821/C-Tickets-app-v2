using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;

namespace TicketsProject
{
    internal class Session
    {
        string token;
        DateTime? expirationDate;

        public Session(string t, DateTime d) 
        {
            token = t;
            expirationDate = d;

        }

        public bool CheckValability()
        {

            if (expirationDate != null && expirationDate > DateTime.UtcNow) 
            {
                return true;
            }
            else
            {
                return false;
            }

        }

    }

}
