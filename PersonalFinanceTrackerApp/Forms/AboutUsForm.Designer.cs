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

            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "AboutUsForm";
            this.Text = "About";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
        }
    }
}