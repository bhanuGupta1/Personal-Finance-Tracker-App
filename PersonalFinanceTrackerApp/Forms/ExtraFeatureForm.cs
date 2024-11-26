
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class ExtraFeatureForm : Form
    {
        private readonly Color magicBlue = Color.FromArgb(0, 200, 255);
        private readonly Color runeGold = Color.FromArgb(255, 215, 0);
        private readonly Color darkStone = Color.FromArgb(15, 15, 20);
        private readonly Font doomFont;

        private TableLayoutPanel mainPanel;
        private Button btnClose;
        private string selectedFeature = "NONE";

        // Feature panels
        private Panel investingPanel;
        private Panel cryptoPanel;
        private Panel forecastPanel;
        private Panel customPanel;
        private Button btnActivate;

        public ExtraFeatureForm()
        {
            InitializeComponent();

            try
            {
                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile("assets/doom.ttf");
                doomFont = new Font(pfc.Families[0], 16);
            }
            catch
            {
                doomFont = new Font("Arial", 16, FontStyle.Bold);
            }

            SetupForm();
            CreateCloseButton();
            CreateMainLayout();
        }

        private void SetupForm()
        {
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = darkStone;
            this.DoubleBuffered = true;
            this.MinimumSize = new Size(1000, 700);

            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && e.Y < 40)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };
        }

        private void CreateMainLayout()
        {
            mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                BackColor = darkStone,
                Padding = new Padding(40)
            };

            mainPanel.RowStyles.Clear();
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));  // Title
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 500));  // Features Grid
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));  // Activation Button

            // Title
            var titleLabel = new Label
            {
                Text = "ARCANE ENHANCEMENTS",
                Font = new Font(doomFont.FontFamily, 36),
                ForeColor = magicBlue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Features Grid
            var featuresGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2,
                Padding = new Padding(20)
            };

            // Create feature panels
            investingPanel = CreateFeaturePanel(
                "INVESTMENT ORACLE",
                "Advanced Investment Analytics\nMarket Predictions\nRisk Assessment",
                "crystal-ball.png",
                magicBlue);

            cryptoPanel = CreateFeaturePanel(
                "CRYPTO SEER",
                "Cryptocurrency Tracking\nBlockchain Analytics\nToken Insights",
                "crypto.png",
                Color.FromArgb(130, 0, 255));

            forecastPanel = CreateFeaturePanel(
                "FUTURE SIGHT",
                "Expense Forecasting\nBudget Projections\nTrend Analysis",
                "forecast.png",
                Color.FromArgb(0, 255, 180));

            customPanel = CreateFeaturePanel(
                "CUSTOM RUNES",
                "Personalized Alerts\nCustom Metrics\nUnique Insights",
                "runes.png",
                runeGold);

            featuresGrid.Controls.Add(investingPanel, 0, 0);
            featuresGrid.Controls.Add(cryptoPanel, 1, 0);
            featuresGrid.Controls.Add(forecastPanel, 0, 1);
            featuresGrid.Controls.Add(customPanel, 1, 1);

            // Activation Button
            btnActivate = new Button
            {
                Text = "ACTIVATE ENHANCEMENT",
                Font = new Font(doomFont.FontFamily, 24),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 100, 120),
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(100, 10, 100, 10),
                Cursor = Cursors.Hand
            };

            btnActivate.FlatAppearance.BorderColor = magicBlue;
            btnActivate.FlatAppearance.BorderSize = 1;
            btnActivate.Click += HandleActivation;

            mainPanel.Controls.Add(titleLabel, 0, 0);
            mainPanel.Controls.Add(featuresGrid, 0, 1);
            mainPanel.Controls.Add(btnActivate, 0, 2);

            this.Controls.Add(mainPanel);
        }

        private Panel CreateFeaturePanel(string title, string description, string iconName, Color accentColor)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(20),
                BackColor = Color.FromArgb(25, 25, 30),
                Padding = new Padding(20)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                BackColor = Color.Transparent
            };

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));  // Title
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); // Icon (placeholder)
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));  // Description

            var titleLabel = new Label
            {
                Text = title,
                Font = new Font(doomFont.FontFamily, 20),
                ForeColor = accentColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var descLabel = new Label
            {
                Text = description,
                Font = new Font(doomFont.FontFamily, 14),
                ForeColor = Color.FromArgb(200, 200, 200),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter
            };

            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(descLabel, 0, 2);

            panel.Controls.Add(layout);

            // Hover and selection effects
            panel.Click += (s, e) =>
            {
                selectedFeature = title;
                HighlightSelectedPanel(panel);
            };

            panel.MouseEnter += (s, e) =>
    }
}
