using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class AboutUsForm : Form
    {
        public AboutUsForm()
        {
            InitializeComponent();
            this.Paint += AboutUsForm_Paint; // Attach Paint event for the custom background
        }

        // Custom Paint event for the background design
        private void AboutUsForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Gradient background
            Rectangle gradientRect = new Rectangle(0, 0, this.Width, this.Height);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                gradientRect,
                Color.FromArgb(25, 25, 50), // Start color
                Color.FromArgb(50, 50, 100), // End color
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillRectangle(brush, gradientRect);
            }

            // Geometric patterns
            using (Pen pen = new Pen(Color.Cyan, 2))
            {
                for (int i = 0; i < this.Width; i += 120)
                {
                    g.DrawEllipse(pen, i, i / 2, 100, 100); // Draw circles
                }
            }

            // Central hexagon
            PointF[] hexagon = GenerateHexagon(new PointF(this.Width / 2, this.Height / 4), 80);
            using (Brush hexBrush = new SolidBrush(Color.FromArgb(100, Color.Cyan)))
            {
                g.FillPolygon(hexBrush, hexagon);
            }
        }

        // Generate a hexagon at the given center point
        private PointF[] GenerateHexagon(PointF center, float radius)
        {
            PointF[] points = new PointF[6];
            for (int i = 0; i < 6; i++)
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
