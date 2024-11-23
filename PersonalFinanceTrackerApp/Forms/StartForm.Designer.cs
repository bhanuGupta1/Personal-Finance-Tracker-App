using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class StartForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblWelcome;
        private Panel gradientPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Initialize the form
            this.components = new System.ComponentModel.Container();
            this.Text = "Personal Finance Tracker";
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 50);

            // Gradient Panel
            this.gradientPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            this.gradientPanel.Paint += new PaintEventHandler(this.GradientPanel_Paint);
            this.Controls.Add(this.gradientPanel);

            // Welcome Label
            this.lblWelcome = new Label
            {
                Text = "Welcome to Personal Finance Tracker",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100
            };
            this.gradientPanel.Controls.Add(this.lblWelcome);

            // Login Button
            this.btnLogin = new Button
            {
