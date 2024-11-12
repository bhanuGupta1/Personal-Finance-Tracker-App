using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class DashboardForm
    {
        private Panel panelHeader;
        private Label lblTotalIncome;
        private Label lblTotalExpenses;
        private Label lblBudgetRemaining;
        private DataGridView dgvExpenses;
        private DataGridView dgvIncome;
        private Chart chartOverview;
        private Button btnAddExpense;
        private Button btnAddIncome;
        private Button btnViewReports;
        private Panel panelFooter;
        private PictureBox backgroundGif;

        private void InitializeComponent()
        {
            // Initialize background GIF
            this.backgroundGif = new PictureBox
            {
                ImageLocation = "starfall-night-sky-mountains-aesthetic-gif-preview-desktop-wallpaper.gif",
                SizeMode = PictureBoxSizeMode.StretchImage,
                Dock = DockStyle.Fill
            };
            this.Controls.Add(this.backgroundGif);
            this.backgroundGif.SendToBack();

            // Form Settings
            this.ClientSize = new Size(1000, 750);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dashboard";

            // Header Panel with a solid color
            this.panelHeader = new Panel
            {
                Size = new Size(1000, 100),
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(60, 60, 85) // Dark solid color
            };

            // Labels in Header
            this.lblTotalIncome = CreateLabel("Total Income: $0", new Point(30, 35), Color.LightGreen);
            this.lblTotalExpenses = CreateLabel("Total Expenses: $0", new Point(350, 35), Color.IndianRed);
            this.lblBudgetRemaining = CreateLabel("Budget Remaining: $0", new Point(670, 35), Color.Khaki);

            this.panelHeader.Controls.Add(this.lblTotalIncome);
            this.panelHeader.Controls.Add(this.lblTotalExpenses);
            this.panelHeader.Controls.Add(this.lblBudgetRemaining);
            this.Controls.Add(this.panelHeader);

            // Chart Overview with a solid background color
            this.chartOverview = new Chart
            {
                Location = new Point(30, 130),
                Size = new Size(920, 300),
                BackColor = Color.FromArgb(70, 70, 90) // Solid color background
            };
            ChartArea chartArea = new ChartArea
            {
                BackColor = Color.Transparent,
                AxisX = { LabelStyle = { ForeColor = Color.LightBlue }, LineColor = Color.LightGray, MajorGrid = { LineColor = Color.Gray } },
                AxisY = { LabelStyle = { ForeColor = Color.LightBlue }, LineColor = Color.LightGray, MajorGrid = { LineColor = Color.Gray } }
            };
            this.chartOverview.ChartAreas.Add(chartArea);
            this.chartOverview.Legends.Add(new Legend
            {
                BackColor = Color.Transparent,
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10)
            });
            this.Controls.Add(this.chartOverview);

            // Data Grid Views with solid background colors
            this.dgvExpenses = CreateDataGridView(new Point(30, 450), new Size(450, 200), Color.FromArgb(60, 60, 85));
            this.dgvIncome = CreateDataGridView(new Point(500, 450), new Size(450, 200), Color.FromArgb(60, 60, 85));
            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.dgvIncome);

            // Footer Panel
            this.panelFooter = new Panel
            {
                Size = new Size(1000, 70),
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(60, 60, 85)
            };

            // Add Expense, Add Income, and View Reports Buttons with Hover Effect and Event Handlers
            this.btnAddExpense = CreateButton("Add Expense", new Point(80, 15), Color.Crimson);
            this.btnAddExpense.Click += new EventHandler(this.btnAddExpense_Click);
            this.btnAddIncome = CreateButton("Add Income", new Point(425, 15), Color.LimeGreen);
            this.btnAddIncome.Click += new EventHandler(this.btnAddIncome_Click);
            this.btnViewReports = CreateButton("View Reports", new Point(770, 15), Color.SteelBlue);
            this.btnViewReports.Click += new EventHandler(this.btnViewReports_Click);

            this.panelFooter.Controls.Add(this.btnAddExpense);
            this.panelFooter.Controls.Add(this.btnAddIncome);
            this.panelFooter.Controls.Add(this.btnViewReports);
            this.Controls.Add(this.panelFooter);

            ((System.ComponentModel.ISupportInitialize)(this.chartOverview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncome)).EndInit();
        }

        // Gradient Background for the Form
        private void DashboardForm_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                Color.FromArgb(60, 130, 230), Color.FromArgb(150, 200, 255), 45))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        // Create a rounded Label with Shadow
        private Label CreateLabel(string text, Point location, Color textColor)
        {
            Label label = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = textColor,
                BackColor = Color.FromArgb(70, 255, 255, 255),
                Size = new Size(250, 40),
                Location = location,
                TextAlign = ContentAlignment.MiddleCenter
            };
            label.Paint += (s, e) =>
            {
                using (var path = new GraphicsPath())
                {
                    path.AddRectangle(label.ClientRectangle);
                    using (var brush = new SolidBrush(Color.FromArgb(50, Color.Black)))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                }
            };
            return label;
        }

        // Create a stylized DataGridView with enhanced visibility
        private DataGridView CreateDataGridView(Point location, Size size)
        {
            DataGridView dgv = new DataGridView
            {
                Location = location,
                Size = size,
                BackgroundColor = Color.FromArgb(45, 45, 65),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.Gray,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    BackColor = Color.FromArgb(60, 60, 85),
                    ForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F),
                    BackColor = Color.FromArgb(50, 50, 70),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(100, 100, 180),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false // Hides row headers for a cleaner look
            };
            return dgv;
        }

        // Create a button with color, rounded corners, hover effect, and event handling
        private Button CreateButton(string text, Point location, Color color)
        {
            Button button = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = location
            };
            button.FlatAppearance.BorderSize = 0;
            button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Light(color, 0.2f);
            button.MouseLeave += (s, e) => button.BackColor = color;
            return button;
        }
    }
}
