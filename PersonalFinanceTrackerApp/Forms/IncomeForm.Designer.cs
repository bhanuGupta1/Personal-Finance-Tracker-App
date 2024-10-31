namespace PersonalFinanceTrackerApp.Forms
{
    partial class IncomeForm
    {
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panelHeader;

        private void InitializeComponent()
        {
            // Panel Header
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();

            // Labels
            this.lblSource = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();

            // TextBoxes
            this.txtSource = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();

            // DateTimePicker
            this.dtpDate = new System.Windows.Forms.DateTimePicker();

            // Save Button
            this.btnSave = new System.Windows.Forms.Button();

            // Form Styling
            this.BackColor = System.Drawing.Color.FromArgb(45, 45, 65);
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Text = "Add Income";

            // Panel Header
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(60, 60, 90);
            this.panelHeader.Size = new System.Drawing.Size(400, 60);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Controls.Add(this.lblTitle);

            // Label Title
            this.lblTitle.Text = "Add New Income";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);

            // Label Source
            this.lblSource.Text = "Source:";
            this.lblSource.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblSource.ForeColor = System.Drawing.Color.White;
            this.lblSource.Location = new System.Drawing.Point(20, 80);

            // TextBox Source
            this.txtSource.Location = new System.Drawing.Point(150, 80);
            this.txtSource.Size = new System.Drawing.Size(200, 30);
            this.txtSource.BackColor = System.Drawing.Color.FromArgb(60, 60, 90);
            this.txtSource.ForeColor = System.Drawing.Color.White;
            this.txtSource.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSource.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Label Amount
            this.lblAmount.Text = "Amount:";
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblAmount.ForeColor = System.Drawing.Color.White;
            this.lblAmount.Location = new System.Drawing.Point(20, 130);

            // TextBox Amount
            this.txtAmount.Location = new System.Drawing.Point(150, 130);
            this.txtAmount.Size = new System.Drawing.Size(200, 30);
            this.txtAmount.BackColor = System.Drawing.Color.FromArgb(60, 60, 90);
            this.txtAmount.ForeColor = System.Drawing.Color.White;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Label Date
            this.lblDate.Text = "Date:";
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(20, 180);

            // DateTimePicker Date
            this.dtpDate.Location = new System.Drawing.Point(150, 180);
            this.dtpDate.Size = new System.Drawing.Size(200, 30);
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dtpDate.CalendarForeColor = System.Drawing.Color.White;
            this.dtpDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(60, 60, 90);

            // Button Save
            this.btnSave.Text = "Save";
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Location = new System.Drawing.Point(140, 230);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // Add controls to the form
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblSource);
            this.Controls.Add(this.txtSource);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.btnSave);
        }
    }
}
