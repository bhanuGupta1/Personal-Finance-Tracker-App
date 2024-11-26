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

            // Team Info
            lblTeam = new Label
            {
                Text = "Developed by Team Apex\n\nContact us at: support@financeapp.com",
                Font = new System.Drawing.Font("Consolas", 10F),
                ForeColor = System.Drawing.Color.LightGray,
                Dock = System.Windows.Forms.DockStyle.Top,
                TextAlign = System.Drawing.ContentAlignment.TopCenter,
                Padding = new System.Windows.Forms.Padding(10)
            };

            // Feedback Form
            pnlFeedbackForm = new Panel
            {
                Dock = System.Windows.Forms.DockStyle.Bottom,
                Padding = new System.Windows.Forms.Padding(20),
                Height = 200
            };

            Label lblFeedbackTitle = new Label
            {
                Text = "Submit Your Feedback",
                Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.Cyan,
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 40,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            txtName = CreateTextBox("Your Name");
            txtEmail = CreateTextBox("Your Email");
            txtFeedback = CreateTextBox("Your Feedback", multiline: true, height: 80);

            btnSubmitFeedback = new Button
            {
                Text = "Submit Feedback",
                Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.DarkOrange,
                Dock = System.Windows.Forms.DockStyle.Bottom,
                Height = 40,
                Margin = new System.Windows.Forms.Padding(10)
            };

            btnSubmitFeedback.Click += new System.EventHandler(this.btnSubmitFeedback_Click);

            pnlFeedbackForm.Controls.Add(btnSubmitFeedback);
            pnlFeedbackForm.Controls.Add(txtFeedback);
            pnlFeedbackForm.Controls.Add(txtEmail);
            pnlFeedbackForm.Controls.Add(txtName);
            pnlFeedbackForm.Controls.Add(lblFeedbackTitle);

            // Add controls to the form
            this.Controls.Add(pnlFeedbackForm);
            this.Controls.Add(lblTeam);
            this.Controls.Add(lblInfo);
            this.Controls.Add(lblMission);
            this.Controls.Add(lblTitle);
            this.Controls.Add(pbLogo);
        }

        private TextBox CreateTextBox(string placeholder, bool multiline = false, int height = 30)
        {
            TextBox textBox = new TextBox
            {
                Text = placeholder,
                Font = new System.Drawing.Font("Consolas", 12F),
                ForeColor = System.Drawing.Color.Gray,
                BackColor = System.Drawing.Color.White,
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = height,
                Multiline = multiline,
                Margin = new System.Windows.Forms.Padding(10)
            };

            textBox.GotFocus += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = string.Empty;
                    textBox.ForeColor = System.Drawing.Color.Black;
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = System.Drawing.Color.Gray;
                }
            };

            return textBox;
        }
    }
}
