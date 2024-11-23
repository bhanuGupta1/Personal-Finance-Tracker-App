namespace PersonalFinanceTrackerApp.Forms
{
    partial class ExpenseForm
    {
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ComboBox cmbExpenseSelector; // New ComboBox
        private System.Windows.Forms.Label lblSelectExpense;

        private void InitializeComponent()
        {
            // Initialize components
            this.lblSelectExpense = new System.Windows.Forms.Label();
            this.cmbExpenseSelector = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            // Label Select Expense
            this.lblSelectExpense.Text = "Select Expense to Edit/Delete:";
            this.lblSelectExpense.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSelectExpense.ForeColor = System.Drawing.Color.White;
            this.lblSelectExpense.Location = new System.Drawing.Point(20, 20);

            // ComboBox Select Expense
            this.cmbExpenseSelector.Location = new System.Drawing.Point(220, 20);
            this.cmbExpenseSelector.Size = new System.Drawing.Size(150, 30);
            this.cmbExpenseSelector.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbExpenseSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpenseSelector.SelectedIndexChanged += new System.EventHandler(this.CmbExpenseSelector_SelectedIndexChanged);

            // Category Label and TextBox
            this.lblCategory.Text = "Category:";
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCategory.ForeColor = System.Drawing.Color.White;
            this.lblCategory.Location = new System.Drawing.Point(20, 70);
            this.txtCategory.Location = new System.Drawing.Point(150, 70);
            this.txtCategory.Size = new System.Drawing.Size(200, 30);

            // Amount Label and TextBox
            this.lblAmount.Text = "Amount:";
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblAmount.ForeColor = System.Drawing.Color.White;
            this.lblAmount.Location = new System.Drawing.Point(20, 120);
            this.txtAmount.Location = new System.Drawing.Point(150, 120);
            this.txtAmount.Size = new System.Drawing.Size(200, 30);

            // Date Label and DatePicker
            this.lblDate.Text = "Date:";
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(20, 170);
            this.dtpDate.Location = new System.Drawing.Point(150, 170);
            this.dtpDate.Size = new System.Drawing.Size(200, 30);

            // Save Button
            this.btnSave.Text = "Save";
            this.btnSave.Location = new System.Drawing.Point(100, 220);
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);

            // Delete Button
            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(220, 220);
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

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
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.txtCategory);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.btnSave);
        }
    }
}
