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
            base.Dispose(disposing);
        }

        private void InitializeBasicComponents()
        {
            this.components = new System.ComponentModel.Container();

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
