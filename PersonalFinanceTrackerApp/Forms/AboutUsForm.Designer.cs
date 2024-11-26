using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class AboutUsForm
    {
        private Label lblTitle;
        private Label lblInfo;
        private PictureBox pbLogo;
        private Label lblMission;
        private Label lblTeam;
        private Button btnSubmitFeedback;
        private Panel pnlFeedbackForm;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtFeedback;

        private void InitializeComponent()
        {
            this.Text = "About Us";
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Logo
            pbLogo = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 100
            };

            string logoPath = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "assets", "logo.png");
            if (System.IO.File.Exists(logoPath))
            {
                pbLogo.Image = System.Drawing.Image.FromFile(logoPath);
            }
            else
            {
                pbLogo.BackColor = System.Drawing.Color.Gray;
            }

            // Title
            lblTitle = new Label
            {
                Text = "About Us",
                Font = new System.Drawing.Font("Consolas", 20F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.Cyan,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 50
            };

            // Mission Statement
            lblMission = new Label
            {
                Text = "Mission: Empowering you to manage your finances with ease and confidence.",
                Font = new System.Drawing.Font("Consolas", 12F),
                ForeColor = System.Drawing.Color.LightGreen,
                Dock = System.Windows.Forms.DockStyle.Top,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Padding = new System.Windows.Forms.Padding(10)
            };

            // Info
            lblInfo = new Label
            {
                Text = "Welcome to Personal Finance Tracker!\n\n" +
                       "Our app helps you:\n" +
                       "✔ Track expenses\n" +
                       "✔ Manage your budget\n" +
                       "✔ Gain financial insights\n" +
                       "✔ Achieve your goals!",
                Font = new System.Drawing.Font("Consolas", 12F),
                ForeColor = System.Drawing.Color.White,
                TextAlign = System.Drawing.ContentAlignment.TopCenter,
                Dock = System.Windows.Forms.DockStyle.Top,
                Padding = new System.Windows.Forms.Padding(20)
            };

            // Add controls to form
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblTitle);
        }
    }
}
