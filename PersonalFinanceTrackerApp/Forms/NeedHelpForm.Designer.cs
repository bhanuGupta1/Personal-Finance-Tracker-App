using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class NeedHelpForm
    {
        private Label lblTitle;
        private Label lblInfo;

        private void InitializeComponent()
        {
            this.Text = "Need Help?";
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(20, 20, 40);

            // Title Label
            this.lblTitle = new Label
            {
                Text = "Need Help?",
                Font = new Font("Consolas", 18F, FontStyle.Bold),
                ForeColor = Color.LimeGreen,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            // Info Label
            this.lblInfo = new Label
            {
                Text = "How can we assist you?\n\n" +
                       "• Forgot your password?\n" +
                       "• Facing technical issues?\n" +
                       "• Need guidance on features?\n\n" +
                       "Contact support@financeapp.com",
                Font = new Font("Consolas", 12F),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter,
                Padding = new Padding(20)
            };

            // Add controls
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblTitle);
        }
    }
}
