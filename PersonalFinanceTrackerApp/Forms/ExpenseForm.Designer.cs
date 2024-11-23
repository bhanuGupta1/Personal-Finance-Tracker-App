namespace PersonalFinanceTrackerApp.Forms
{
    partial class ExpenseForm
    {
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblSelectExpense;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbExpenseSelector;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;

        private void InitializeComponent()
        {
            // Initialize Components
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblSelectExpense = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cmbExpenseSelector = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            // Form Properties
            this.ClientSize = new System.Drawing.Size(450, 350);
            this.BackColor = System.Drawing.Color.FromArgb(40, 40, 70);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Text = "Expense Management";

            // Title Label
            this.lblTitle.Text = "Manage Expenses";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(400, 40);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Label Select Expense
            this.lblSelectExpense.Text = "Select Expense to Edit/Delete:";
            this.lblSelectExpense.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelectExpense.ForeColor = System.Drawing.Color.LightGray;
            this.lblSelectExpense.Location = new System.Drawing.Point(20, 60);
            this.lblSelectExpense.Size = new System.Drawing.Size(200, 20);

            // ComboBox Select Expense
            this.cmbExpenseSelector.Location = new System.Drawing.Point(230, 60);
            this.cmbExpenseSelector.Size = new System.Drawing.Size(180, 30);
            this.cmbExpenseSelector.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbExpenseSelector.BackColor = System.Drawing.Color.White;
            this.cmbExpenseSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpenseSelector.SelectedIndexChanged += new System.EventHandler(this.CmbExpenseSelector_SelectedIndexChanged);

            // Label Category
            this.lblCategory.Text = "Category:";
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCategory.ForeColor = System.Drawing.Color.White;
            this.lblCategory.Location = new System.Drawing.Point(20, 110);
            this.lblCategory.Size = new System.Drawing.Size(100, 25);

            // TextBox Category
            this.txtCategory.Location = new System.Drawing.Point(150, 110);
            this.txtCategory.Size = new System.Drawing.Size(260, 30);
            this.txtCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCategory.BackColor = System.Drawing.Color.FromArgb(50, 50, 90);
            this.txtCategory.ForeColor = System.Drawing.Color.White;
            this.txtCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Label Amount
            this.lblAmount.Text = "Amount:";
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblAmount.ForeColor = System.Drawing.Color.White;
            this.lblAmount.Location = new System.Drawing.Point(20, 160);
            this.lblAmount.Size = new System.Drawing.Size(100, 25);

            // TextBox Amount
            this.txtAmount.Location = new System.Drawing.Point(150, 160);
            this.txtAmount.Size = new System.Drawing.Size(260, 30);
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAmount.BackColor = System.Drawing.Color.FromArgb(50, 50, 90);
            this.txtAmount.ForeColor = System.Drawing.Color.White;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Label Date
            this.lblDate.Text = "Date:";
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(20, 210);
            this.lblDate.Size = new System.Drawing.Size(100, 25);

            // DateTimePicker Date
            this.dtpDate.Location = new System.Drawing.Point(150, 210);
            this.dtpDate.Size = new System.Drawing.Size(260, 30);
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDate.CalendarForeColor = System.Drawing.Color.White;
            this.dtpDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(50, 50, 90);

            // Save Button
            this.btnSave.Text = "Save";
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(100, 270);
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);

            // Delete Button
            this.btnDelete.Text = "Delete";
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.BackColor = System.Drawing.Color.DarkRed;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(250, 270);
            this.btnDelete.Size = new System.Drawing.Size(100, 40);
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            // Add Controls to Form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSelectExpense);
            this.Controls.Add(this.cmbExpenseSelector);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.txtCategory);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
        }
    }
}
