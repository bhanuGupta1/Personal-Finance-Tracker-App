using System;
using System.Windows.Forms;
using PersonalFinanceTrackerApp.Forms;

namespace PersonalFinanceTrackerApp
{
    static class OnboardingTestProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Launch the OnboardingForm for independent testing
            Application.Run(new OnboardingForm());
        }
    }
}
