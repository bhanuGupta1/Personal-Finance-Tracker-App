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
        private System.Windows.Forms.Button btnDelete; // Delete Button
        private System.Windows.Forms.ComboBox cmbIncomeSelector; // ComboBox for selecting income
        private System.Windows.Forms.Label lblSelectIncome;

        private void InitializeComponent()
        {
            // Initialize Components
            this.lblSelectIncome = new System.Windows.Forms.Label();
            this.cmbIncomeSelector = new System.Windows.Forms.ComboBox();
            this.lblSource = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.txtSource = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            // Label Select Income
            this.lblSelectIncome.Text = "Select Income to Edit/Delete:";
            this.lblSelectIncome.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSelectIncome.ForeColor = System.Drawing.Color.White;
            this.lblSelectIncome.Location = new System.Drawing.Point(20, 20);

            // ComboBox Select Income
            this.cmbIncomeSelector.Location = new System.Drawing.Point(220, 20);
            this.cmbIncomeSelector.Size = new System.Drawing.Size(150, 30);
            this.cmbIncomeSelector.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbIncomeSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIncomeSelector.SelectedIndexChanged += new System.EventHandler(this.CmbIncomeSelector_SelectedIndexChanged);

            // Label Source
            this.lblSource.Text = "Source:";
            this.lblSource.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSource.ForeColor = System.Drawing.Color.White;
            this.lblSource.Location = new System.Drawing.Point(20, 70);
            this.txtSource.Location = new System.Drawing.Point(150, 70);
            this.txtSource.Size = new System.Drawing.Size(200, 30);

            // Label Amount
            this.lblAmount.Text = "Amount:";
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblAmount.ForeColor = System.Drawing.Color.White;
            this.lblAmount.Location = new System.Drawing.Point(20, 120);
            this.txtAmount.Location = new System.Drawing.Point(150, 120);
            this.txtAmount.Size = new System.Drawing.Size(200, 30);

            // Label Date
            this.lblDate.Text = "Date:";
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(20, 170);
            this.dtpDate.Location = new System.Drawing.Point(150, 170);
            this.dtpDate.Size = new System.Drawing.Size(200, 30);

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
