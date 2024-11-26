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

        private Font mainFont;
        private Font titleFont;
        private Font symbolFont;

        private TableLayoutPanel mainPanel;
        private Button btnClose;
        private string selectedFeature = "NONE";
        private Panel currentlySelectedPanel = null;

        // Feature panels
        private Panel investingPanel;
        private Panel cryptoPanel;
        private Panel forecastPanel;
        private Panel customPanel;
        private Button btnActivate;

        public ExtraFeatureForm()
        {
            InitializeComponent();
            SetupFonts();
            SetupForm();
            CreateCloseButton();
            CreateMainLayout();
        }

        private void SetupFonts()
        {
            try
            {
                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile("assets/CrusedMarrie.ttf");
                mainFont = new Font(pfc.Families[0], 14, FontStyle.Regular);
                titleFont = new Font(pfc.Families[0], 24, FontStyle.Bold);
                symbolFont = new Font(pfc.Families[0], 36, FontStyle.Bold);
            }
            catch
            {
                // Fallback fonts if custom font fails to load
                mainFont = new Font("Segoe UI", 14, FontStyle.Regular);
                titleFont = new Font("Segoe UI", 24, FontStyle.Bold);
                symbolFont = new Font("Segoe UI", 36, FontStyle.Bold);
            }
        }

        private void SetupForm()
        {
            this.Size = new Size(1600, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = darkStone;
            this.DoubleBuffered = true;
            this.MinimumSize = new Size(1000, 700);

            // Enable form dragging
            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && e.Y < 40)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };

            // Enable Escape key to close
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
                Padding = new Padding(20)
            };

            mainPanel.RowStyles.Clear();
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));   // Title
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Features Grid
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));   // Activation Button

            // Title
            var titleLabel = new Label
            {
                Text = "ARCANE ENHANCEMENTS",
                Font = titleFont,
                ForeColor = magicBlue,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false
            };

            // Features Grid
            var featuresGrid = CreateFeaturesGrid();

            // Activation Button
            btnActivate = new Button
            {
                Text = "ACTIVATE ENHANCEMENT",
                Font = titleFont,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 100, 120),
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(80, 10, 80, 10),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = true
            };

            btnActivate.FlatAppearance.BorderColor = magicBlue;
            btnActivate.FlatAppearance.BorderSize = 1;
            btnActivate.Click += HandleActivation;

            mainPanel.Controls.Add(titleLabel, 0, 0);
            mainPanel.Controls.Add(featuresGrid, 0, 1);
            mainPanel.Controls.Add(btnActivate, 0, 2);

            this.Controls.Add(mainPanel);
        }

        private TableLayoutPanel CreateFeaturesGrid()
        {
            var featuresGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2,
                Padding = new Padding(10)
            };

            featuresGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            featuresGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            featuresGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            featuresGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            investingPanel = CreateFeaturePanel(
                "INVESTMENT ORACLE",
                "Advanced Investment Analytics\nMarket Predictions\nRisk Assessment",
                "☯",
                magicBlue);

            cryptoPanel = CreateFeaturePanel(
                "CRYPTO SEER",
                "Cryptocurrency Tracking\nBlockchain Analytics\nToken Insights",
                "₿",
                Color.FromArgb(130, 0, 255));

            forecastPanel = CreateFeaturePanel(
                "FUTURE SIGHT",
                "Expense Forecasting\nBudget Projections\nTrend Analysis",
                "◈",
                Color.FromArgb(0, 255, 180));

            customPanel = CreateFeaturePanel(
                "CUSTOM RUNES",
                "Personalized Alerts\nCustom Metrics\nUnique Insights",
                "⚡",
                runeGold);

            featuresGrid.Controls.Add(investingPanel, 0, 0);
            featuresGrid.Controls.Add(cryptoPanel, 1, 0);
            featuresGrid.Controls.Add(forecastPanel, 0, 1);
            featuresGrid.Controls.Add(customPanel, 1, 1);

            return featuresGrid;
        }

        private Panel CreateFeaturePanel(string title, string description, string symbol, Color accentColor)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                BackColor = Color.FromArgb(25, 25, 30),
                Padding = new Padding(15),
                Cursor = Cursors.Hand
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                BackColor = Color.Transparent
            };

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // Title
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));  // Symbol
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Description

            var titleLabel = new Label
            {
                Text = title,
                Font = mainFont,
                ForeColor = accentColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Cursor = Cursors.Hand
            };

            var symbolLabel = new Label
            {
                Text = symbol,
                Font = symbolFont,
                ForeColor = accentColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Cursor = Cursors.Hand
            };

            var descLabel = new Label
            {
                Text = description,
                Font = mainFont,
                ForeColor = Color.FromArgb(200, 200, 200),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter,
                AutoSize = false,
                Cursor = Cursors.Hand
            };

            // Add click handlers to all controls
            void HandlePanelClick(object sender, EventArgs e)
            {
                if (currentlySelectedPanel != panel)
                {
                    selectedFeature = title;
                    if (currentlySelectedPanel != null)
                    {
                        currentlySelectedPanel.BackColor = Color.FromArgb(25, 25, 30);
                    }
                    panel.BackColor = Color.FromArgb(45, 45, 50);
                    currentlySelectedPanel = panel;
                    panel.Invalidate();
                }
            }

            // Attach click handler to all controls
            panel.Click += HandlePanelClick;
            titleLabel.Click += HandlePanelClick;
            symbolLabel.Click += HandlePanelClick;
            descLabel.Click += HandlePanelClick;
            layout.Click += HandlePanelClick;

            // Simplified hover effects
            EventHandler mouseEnter = (s, e) =>
            {
                if (currentlySelectedPanel != panel)
                {
                    panel.BackColor = Color.FromArgb(35, 35, 40);
                }
            };

            EventHandler mouseLeave = (s, e) =>
            {
                if (currentlySelectedPanel != panel)
                {
                    panel.BackColor = Color.FromArgb(25, 25, 30);
                }
            };

            // Attach hover handlers
            panel.MouseEnter += mouseEnter;
            panel.MouseLeave += mouseLeave;
            titleLabel.MouseEnter += mouseEnter;
            titleLabel.MouseLeave += mouseLeave;
            symbolLabel.MouseEnter += mouseEnter;
            symbolLabel.MouseLeave += mouseLeave;
            descLabel.MouseEnter += mouseEnter;
            descLabel.MouseLeave += mouseLeave;
            layout.MouseEnter += mouseEnter;
            layout.MouseLeave += mouseLeave;

            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(symbolLabel, 0, 1);
            layout.Controls.Add(descLabel, 0, 2);

            panel.Controls.Add(layout);
            return panel;
        }

        private void HighlightSelectedPanel(Panel selectedPanel)
        {
            foreach (Control c in mainPanel.Controls)
            {
                if (c is TableLayoutPanel grid)
                {
                    foreach (Control gridControl in grid.Controls)
                    {
                        if (gridControl is Panel panel)
                        {
                            panel.BackColor = (panel == selectedPanel)
                                ? Color.FromArgb(45, 45, 50)
                                : Color.FromArgb(25, 25, 30);
                        }
                    }
                }
            }
        }

        private void HandleActivation(object sender, EventArgs e)
        {
            if (selectedFeature == "NONE")
            {
                MessageBox.Show(
                    "SELECT AN ENHANCEMENT FIRST",
                    "NO SELECTION",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                $"{selectedFeature} HAS BEEN ACTIVATED\n\nNEW POWERS AWAIT",
                "ENHANCEMENT ACTIVATED",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void CreateCloseButton()
        {
            btnClose = new Button
            {
                Text = "×",
                Font = new Font(mainFont.FontFamily, 18, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(this.Width - 45, 5),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 30, 35),
                ForeColor = magicBlue,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = true
            };

            btnClose.FlatAppearance.BorderColor = magicBlue;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
            btnClose.BringToFront();
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            mainFont?.Dispose();
            titleFont?.Dispose();
            symbolFont?.Dispose();
        }
    }
}