using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace TicketsProject
{
    internal static class SessionManager
    {
        public static Session CurrentSession { get; private set; }

        public static void SetSession(string t, DateTime d)
        {
            CurrentSession = new Session(t, d);
        }

        public static void ClearSession()
        {
            CurrentSession = null;
        }

        public static bool SessionValid()
        {
            if (CurrentSession == null)
                return false;
            
            //MessageBox.Show(CurrentSession.ToString());

            return CurrentSession.CheckValability();
        }
    }
}
