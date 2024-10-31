using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PersonalFinanceTrackerApp.Forms
{
    partial class ReportsForm
    {
        private Chart chartOverview;
        private Label lblTitle;
        private Panel panelHeader;

        private void InitializeComponent()
        {
            // Initialize components
            this.chartOverview = new Chart();
            this.lblTitle = new Label();
            this.panelHeader = new Panel();

            // ChartArea Setup
            ChartArea chartArea = new ChartArea("MainChart");
            chartArea.AxisX.Title = "Date";
            chartArea.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            chartArea.AxisY.Title = "Amount";
            chartArea.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chartOverview.ChartAreas.Add(chartArea);

            // Panel Header Configuration
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(60, 60, 90);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Size = new System.Drawing.Size(800, 60);
            this.panelHeader.Controls.Add(this.lblTitle);

            // Title Label Configuration
            this.lblTitle.Text = "Financial Overview";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);

            // Chart Overview Configuration
            this.chartOverview.BackColor = System.Drawing.Color.FromArgb(45, 45, 65);
            this.chartOverview.Location = new System.Drawing.Point(12, 80);
            this.chartOverview.Size = new System.Drawing.Size(760, 350);
            this.chartOverview.TabIndex = 0;
            this.chartOverview.Text = "chartOverview";

            // ReportsForm Configuration
            this.BackColor = System.Drawing.Color.FromArgb(40, 40, 55);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chartOverview);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "ReportsForm";
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.ReportsForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.chartOverview)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
