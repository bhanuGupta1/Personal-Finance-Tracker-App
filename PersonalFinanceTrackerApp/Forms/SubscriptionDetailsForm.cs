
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
        // Additional logic can go here
    }
}
