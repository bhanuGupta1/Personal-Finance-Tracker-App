using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class SubscriptionDetailsForm
    {
        private Label lblTitle;
        private Label lblInfo;

        private void InitializeComponent()
        {
            this.Text = "Subscription Details";
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(10, 10, 25);

            // Title Label
            this.lblTitle = new Label
            {
                Text = "Subscription Plans",
                Font = new Font("Consolas", 18F, FontStyle.Bold),
                ForeColor = Color.Magenta,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            // Info Label
            this.lblInfo = new Label
            {
                Text = "Choose a Plan:\n\n" +
                       "• Free: Limited features.\n" +
                       "• Premium: $9.99/month.\n" +
                       "• Annual: $99.99/year.\n\n" +
                       "Upgrade for unlimited features!",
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
