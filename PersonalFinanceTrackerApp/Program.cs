using System;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Data;
using PersonalFinanceTrackerApp.Forms;

namespace PersonalFinanceTrackerApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DataHandler.InitializeDataFiles();
            Application.Run(new LoginForm()); // Start with the Login Form
        }
    }
}
