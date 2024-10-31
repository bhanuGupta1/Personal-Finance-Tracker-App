using System;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;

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
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // Form styling
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.BackColor = System.Drawing.Color.FromArgb(50, 50, 70);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // panelMain
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(30, 30, 45);
            this.panelMain.Size = new System.Drawing.Size(340, 240);
            this.panelMain.Location = new System.Drawing.Point(30, 30);
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.txtEmail);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.btnRegister);
            this.Controls.Add(this.panelMain);

            // lblTitle
            this.lblTitle.Text = "Create Account";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Size = new System.Drawing.Size(220, 40);
            this.lblTitle.Location = new System.Drawing.Point(60, 20);

            // txtEmail (with placeholder workaround)
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.Gray;
            this.txtEmail.Text = "Email";
            this.txtEmail.GotFocus += new System.EventHandler(this.RemoveText);
            this.txtEmail.LostFocus += new System.EventHandler(this.AddText);
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
