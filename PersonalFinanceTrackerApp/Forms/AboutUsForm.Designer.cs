using System;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class AboutUsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel mainContainer;
        private TableLayoutPanel contentPanel;
        private Label missionLabel;
        private Label featuresLabel;
        private Panel feedbackPanel;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtFeedback;
        private Button btnSubmit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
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
