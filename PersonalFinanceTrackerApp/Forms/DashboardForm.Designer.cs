namespace PersonalFinanceTrackerApp.Forms
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Initialize ToolTip
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);

            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "DashboardForm";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.DashboardForm_Load);

            this.ResumeLayout(false);
        }

        #endregion

        private DataGridView CreateDataGridView(Point location, Size size, Color backgroundColor)
        {
            return new DataGridView
            {
                Location = location,
                Size = size,
                BackgroundColor = backgroundColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.Gray,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    BackColor = backgroundColor,
                    ForeColor = Color.White
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = backgroundColor,
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(120, 100, 100, 180)
                },
                RowHeadersVisible = false
            };
        }

        private Button CreateButton(string text, Point location, Color baseColor)
        {
            Button button = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = baseColor,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = location
            };
            button.FlatAppearance.BorderSize = 0;
            button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Light(baseColor, 0.2f);
            button.MouseLeave += (s, e) => button.BackColor = baseColor;
            return button;
        }
    }
}
