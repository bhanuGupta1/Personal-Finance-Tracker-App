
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

            contentTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(20, 20, 25)
            };

            contentTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));  // Name
            contentTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));  // Email
            contentTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 150)); // Message
            contentTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // Button
            contentTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Remaining space

            // Create input controls
            txtName = CreateStyledTextBox("ENTER IDENTIFIER");
            txtEmail = CreateStyledTextBox("ENTER COMM CHANNEL");
            txtMessage = CreateStyledTextBox("ENTER MESSAGE", true);
            btnSubmit = CreateStyledButton("TRANSMIT REQUEST");

            contentTable.Controls.Add(txtName, 0, 0);
            contentTable.Controls.Add(txtEmail, 0, 1);
            contentTable.Controls.Add(txtMessage, 0, 2);
            contentTable.Controls.Add(btnSubmit, 0, 3);

            mainPanel.Controls.Add(contentTable);
            mainPanel.Controls.Add(titleLabel);
            this.Controls.Add(mainPanel);
        }

        private TextBox CreateStyledTextBox(string placeholder, bool multiline = false)
        {
            var txt = new TextBox
            {
                Text = placeholder,
                Font = new Font(doomFont.FontFamily, 12),
                ForeColor = Color.Gray,
                BackColor = Color.FromArgb(25, 25, 30),
                Multiline = multiline,
                Height = multiline ? 140 : 40,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Margin = new Padding(5),
                Padding = new Padding(10, 5, 10, 5)
            };

            var container = new Panel
            {
                Padding = new Padding(1),
                Margin = new Padding(5),
                BackColor = neonBlue,
                Dock = DockStyle.Fill
            };

            txt.Enter += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = neonBlue;
                }
            };

            txt.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };

            container.Controls.Add(txt);
            return txt;
        }

        private Button CreateStyledButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font(doomFont.FontFamily, 12),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 100, 100),
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(5)
            };

            btn.FlatAppearance.BorderColor = neonBlue;
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += (s, e) => HandleSubmit();

            return btn;
        }

        private void HandleSubmit()
        {
            if (ValidateForm())
            {
                MessageBox.Show("REQUEST TRANSMITTED", "SUCCESS",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            }
        }

        private bool ValidateForm()
        {
            if (txtName.Text == "ENTER IDENTIFIER" ||
                txtEmail.Text == "ENTER COMM CHANNEL" ||
                txtMessage.Text == "ENTER MESSAGE")
            {
                MessageBox.Show("ALL FIELDS REQUIRED", "VALIDATION ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ResetForm()
        {
            txtName.Text = "ENTER IDENTIFIER";
            txtEmail.Text = "ENTER COMM CHANNEL";
            txtMessage.Text = "ENTER MESSAGE";
            txtName.ForeColor = txtEmail.ForeColor = txtMessage.ForeColor = Color.Gray;
        }

        // P/Invoke for form dragging
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
    }
}