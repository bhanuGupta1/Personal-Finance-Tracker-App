using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class AboutUsForm
    {
        private Label lblTitle;
        private Label lblInfo;

        private void InitializeComponent()
        {
            this.Text = "About Us";
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 15, 30); // Sci-fi dark background

            // Title Label
            this.lblTitle = new Label
            {
                Text = "About Us",
                Font = new Font("Consolas", 18F, FontStyle.Bold),
                ForeColor = Color.Cyan,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            // Info Label
            this.lblInfo = new Label
            {
                Text = "Welcome to Personal Finance Tracker!\n\n" +
                       "Our app empowers you to track your expenses, manage your budget, " +
                       "and gain insights into your finances.",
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
