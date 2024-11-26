
using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class NeedHelpForm : Form
    {
        private readonly Color neonBlue = Color.FromArgb(0, 255, 255);
        private Button btnClose;
        private readonly Font doomFont;
        private Panel mainPanel;
        private TableLayoutPanel contentTable;
        private TextBox txtName, txtEmail, txtMessage;
        private Button btnSubmit;

        public NeedHelpForm()
        {
            InitializeComponent();
            try
            {
                PrivateFontCollection pfc = new PrivateFontCollection();
                pfc.AddFontFile("assets/cyberpunk.ttf");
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
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(10, 10, 15);
            this.ForeColor = neonBlue;
            this.DoubleBuffered = true;

            // Enable form drag
            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && e.Y < 40)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };

            // Close on Escape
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
                BackColor = Color.FromArgb(20, 20, 25),
                ForeColor = neonBlue,
                Cursor = Cursors.Hand
            };

            btnClose.FlatAppearance.BorderColor = neonBlue;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void CreateMainLayout()
        {
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(15, 15, 20)
            };

            // Title Label
            Label titleLabel = new Label
            {
                Text = "SYSTEM ASSISTANCE",
                Font = doomFont,
                ForeColor = neonBlue,
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };
        // Add any additional methods or event handlers here
    }
}
