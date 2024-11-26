
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class SubscriptionDetailsForm : Form
    {
        // Colors
        private readonly Color embersGlow = Color.FromArgb(255, 146, 0);
        private readonly Color ashGray = Color.FromArgb(140, 140, 140);
        private readonly Color darkStone = Color.FromArgb(20, 20, 22);

        // Fonts
        private readonly Font doomFont;

        // Form state
        private string selectedPlan = "HOLLO";

        // Controls
        private Button btnClose;
        private TableLayoutPanel mainPanel;
        private TableLayoutPanel subscriptionPanel;
        private Button btnSubscribe;
        private Label lblTitle;
        private Label lblSubTitle;

        // Radio Buttons
        private RadioButton rdoHollo;
        private RadioButton rdoKnight;
        private RadioButton rdoLord;

        public SubscriptionDetailsForm()
        {
            InitializeComponent();

            try
            {
                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile("assets/OptimusPrincepsSemiBold.ttf");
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
            this.Size = new Size(1900, 1650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = darkStone;
            this.DoubleBuffered = true;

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

        private void CreateCloseButton()
        {
            btnClose = new Button
            {
                Text = "×",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(this.Width - 45, 5),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 30, 32),
                ForeColor = embersGlow,
                Cursor = Cursors.Hand
            };

            btnClose.FlatAppearance.BorderColor = embersGlow;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
            btnClose.BringToFront();
        }

        private void CreateMainLayout()
        {
            mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 1,
                BackColor = darkStone,
                Padding = new Padding(20)
            };

            mainPanel.RowStyles.Clear();
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));

            // Title
            lblTitle = new Label
            {
                Text = "COVENANT OF SUBSCRIPTION",
                Font = new Font(doomFont.FontFamily, 28),
                ForeColor = embersGlow,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Subtitle
            lblSubTitle = new Label
            {
                Text = "Choose Your Path, Bearer of Finance",
                Font = new Font(doomFont.FontFamily, 16),
                ForeColor = ashGray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Create subscription panel
            subscriptionPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.FromArgb(25, 25, 27),
                Margin = new Padding(0, 10, 0, 10)
            };

            subscriptionPanel.ColumnStyles.Clear();
            subscriptionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            subscriptionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            subscriptionPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            // Add subscription tiers
            CreateSubscriptionTiers();
            CreateBenefitsPanel();

            mainPanel.Controls.Add(lblTitle, 0, 0);
            mainPanel.Controls.Add(lblSubTitle, 0, 1);
            mainPanel.Controls.Add(subscriptionPanel, 0, 2);

            this.Controls.Add(mainPanel);
        }

        private void CreateSubscriptionTiers()
        {
            var holloPanel = CreateSubscriptionTier("HOLLO", "Monthly Covenant", "$9.99/month", true);
            var knightPanel = CreateSubscriptionTier("KNIGHT", "Quarterly Alliance", "$24.99/quarter", false);
            var lordPanel = CreateSubscriptionTier("LORD", "Yearly Dominion", "$89.99/year", false);

            subscriptionPanel.Controls.Add(holloPanel);
            subscriptionPanel.Controls.Add(knightPanel);
            subscriptionPanel.Controls.Add(lordPanel);
        }

        private Panel CreateSubscriptionTier(string title, string description, string price, bool isDefault)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                BackColor = Color.FromArgb(30, 30, 32),
                Padding = new Padding(10)
            };

            var radio = new RadioButton
            {
                Text = title,
                Font = new Font(doomFont.FontFamily, 16),
                ForeColor = embersGlow,
                BackColor = Color.Transparent,
                Location = new Point(10, 10),
                AutoSize = false,
                Size = new Size(panel.Width - 20, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Checked = isDefault
            };

            switch (title)
            {
                case "HOLLO": rdoHollo = radio; break;
                case "KNIGHT": rdoKnight = radio; break;
                case "LORD": rdoLord = radio; break;
            }

            var descLabel = new Label
            {
                Text = description,
                Font = new Font(doomFont.FontFamily, 12),
                ForeColor = ashGray,
                BackColor = Color.Transparent,
                Location = new Point(10, 60),
                AutoSize = false,
                Size = new Size(panel.Width - 20, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var priceLabel = new Label
            {
                Text = price,
                Font = new Font(doomFont.FontFamily, 14),
                ForeColor = ashGray,
                BackColor = Color.Transparent,
                Location = new Point(10, 100),
                AutoSize = false,
                Size = new Size(panel.Width - 20, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            radio.CheckedChanged += (s, e) =>
            {
                if (radio.Checked)
                {
                    selectedPlan = title;
                    panel.BackColor = Color.FromArgb(40, 40, 42);
                }
                else
                {
                    panel.BackColor = Color.FromArgb(30, 30, 32);
                }
            };

            panel.Click += (s, e) => radio.Checked = true;
            descLabel.Click += (s, e) => radio.Checked = true;
            priceLabel.Click += (s, e) => radio.Checked = true;

            panel.Controls.Add(radio);
            panel.Controls.Add(descLabel);
            panel.Controls.Add(priceLabel);

            return panel;
        }

        private void CreateBenefitsPanel()
        {
            var benefitsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                BackColor = Color.FromArgb(25, 25, 27)
            };

            benefitsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            benefitsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

            var benefitsLabel = new Label
            {
                Text = "COVENANT BENEFITS:\n\n" +
                      "• Premium Financial Tools Access\n" +
                      "• Advanced Portfolio Analytics\n" +
                      "• Priority Support Channel\n" +
                      "• Custom Alert System",
                Font = new Font(doomFont.FontFamily, 14),
                ForeColor = ashGray,
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                TextAlign = ContentAlignment.TopLeft
            };

            btnSubscribe = new Button
            {
                Text = "SEAL THE COVENANT",
                Font = new Font(doomFont.FontFamily, 16),
                ForeColor = Color.FromArgb(255, 230, 200),
                BackColor = Color.FromArgb(60, 40, 20),
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(20),
                Cursor = Cursors.Hand
            };

            btnSubscribe.FlatAppearance.BorderColor = embersGlow;
            btnSubscribe.FlatAppearance.BorderSize = 1;
            btnSubscribe.Click += HandleSubscription;

            benefitsPanel.Controls.Add(benefitsLabel, 0, 0);
            benefitsPanel.Controls.Add(btnSubscribe, 0, 1);

            mainPanel.Controls.Add(benefitsPanel, 0, 3);
        }

        private void HandleSubscription(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"YOU HAVE CHOSEN THE {selectedPlan} COVENANT\n\nPREPARE FOR THE JOURNEY AHEAD",
                "COVENANT ESTABLISHED",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            doomFont?.Dispose();
        }
    }
}
