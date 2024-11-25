using System;
using System.Windows.Forms;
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
            Application.Run(new StartForm()); // Start with the Login Form
        }
    }
}
