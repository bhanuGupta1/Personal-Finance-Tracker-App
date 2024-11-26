using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class ExtraFeatureForm
    {
        private Label lblTitle;
        private Label lblInfo;

        private void InitializeComponent()
        {
            this.Text = "Analytics Summary";
            this.ClientSize = new System.Drawing.Size(650, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 50); // Sci-fi themed background

            // Title Label
            this.lblTitle = new Label
            {
                Text = "Analytics Summary",
                Font = new Font("Consolas", 18F, FontStyle.Bold),
                ForeColor = Color.Cyan,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            // Info Label
            this.lblInfo = new Label
            {
                Text = "Overview:\n\n" +
                       "• Spending: $2000/month.\n" +
                       "• Budget Usage: 85%.\n" +
                       "• Top Categories: Food, Transport, Entertainment.\n\n" +
                       "Optimize your spending today!",
                Font = new Font("Consolas", 12F),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter,
                Padding = new Padding(20)
            };

            // Add controls to form
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblTitle);
        }
    }
}
