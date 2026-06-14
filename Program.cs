using System;
using System.Windows.Forms;

namespace RealtimeInventoryManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseManager.Instance.InitializeDatabase();
            Application.Run(new LoginForm());
        }
    }
}
