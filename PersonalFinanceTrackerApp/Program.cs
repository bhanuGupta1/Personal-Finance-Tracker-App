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
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Create and run the StartForm
                using (var startForm = new StartForm())
                {
                    Application.Run(startForm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}