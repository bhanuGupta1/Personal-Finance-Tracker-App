using System;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class AboutUsForm : Form
    {
        private readonly Timer animationTimer = new Timer();
        private float glowValue = 0;
        private bool glowIncreasing = true;
        private readonly Color doomRed = Color.FromArgb(255, 40, 40);
        private Button btnClose;

        public AboutUsForm()
        {
            InitializeBasicComponents();
            InitializeFormComponents();

            this.animationTimer.Interval = 100;
            this.animationTimer.Tick += AnimationTimer_Tick;
            this.animationTimer.Start();

            this.Load += AboutUsForm_Load;
            this.Resize += AboutUsForm_Resize;
        }

        private void AboutUsForm_Load(object sender, EventArgs e)
        {
            InitializeCloseButton();
            UpdateCloseButtonPosition();
        }

        private void AboutUsForm_Resize(object sender, EventArgs e)
        {
            UpdateCloseButtonPosition();
        }

        private void UpdateCloseButtonPosition()
        {
            if (btnClose != null)
            {
                btnClose.Location = new Point(this.Width - btnClose.Width - 10, 10);
            }
        }

        private void InitializeFormComponents()
        {
            mainContainer = new Panel
            {
                float angle = (float)(i * Math.PI / 3); // 60-degree increments
                points[i] = new PointF(
                    center.X + radius * (float)Math.Cos(angle),
                    center.Y + radius * (float)Math.Sin(angle)
                );
            }
            return points;
        }

        // Feedback submission logic
        private void btnSubmitFeedback_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string feedback = txtFeedback.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(feedback))
            {
                MessageBox.Show("Please fill out all fields before submitting.", "Incomplete Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Thank you, {name}! Your feedback has been submitted.", "Feedback Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear feedback fields
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtFeedback.Text = string.Empty;
        }
    }
}
