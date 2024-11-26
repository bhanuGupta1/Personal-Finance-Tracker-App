using System;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Forms
{
    public partial class AboutUsForm : Form
    {
        private readonly Timer animationTimer = new Timer();
        private float glowValue = 0;
        private bool glowIncreasing = true;
        private readonly Color doomRed = Color.FromArgb(255, 40, 40);
        private Button btnClose;

        public AboutUsForm()
        {
            InitializeBasicComponents();
            InitializeFormComponents();

            this.animationTimer.Interval = 100;
            this.animationTimer.Tick += AnimationTimer_Tick;
            this.animationTimer.Start();

            this.Load += AboutUsForm_Load;
            this.Resize += AboutUsForm_Resize;
        }

        private void AboutUsForm_Load(object sender, EventArgs e)
        {
            InitializeCloseButton();
            UpdateCloseButtonPosition();
        }

        private void AboutUsForm_Resize(object sender, EventArgs e)
        {
            UpdateCloseButtonPosition();
        }

        private void UpdateCloseButtonPosition()
        {
            if (btnClose != null)
            {
                btnClose.Location = new Point(this.Width - btnClose.Width - 10, 10);
            }
        }

        private void InitializeFormComponents()
        {
            mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(25, 25, 25)
            };

            contentPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 1,
                BackColor = Color.Transparent,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            contentPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            contentPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            contentPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            contentPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));

            var titleLabel = new Label
            {
                Text = "ABOUT THE SLAYER'S FINANCES",
                Font = new Font("Arial Black", 32, FontStyle.Bold),
                ForeColor = doomRed,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                AutoSize = true
            };

            var missionPanel = CreatePanel();
            missionLabel = new Label
            {
                Text = "CONQUER YOUR FINANCES\nLIKE A SLAYER CONQUERS DEMONS",
                Font = new Font("Arial Black", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 200, 200),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                AutoSize = true
            };
            missionPanel.Controls.Add(missionLabel);

            var featuresPanel = CreatePanel();
            featuresLabel = new Label
            {
                Text = "█ RUTHLESS EXPENSE TRACKING\n" +
                      "█ DEMON-PROOF SECURITY\n" +
                      "█ BRUTAL FINANCIAL ANALYSIS\n" +
                      "█ UNSTOPPABLE WEALTH GROWTH",
                Font = new Font("Consolas", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 180, 180),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                AutoSize = true
            };
            featuresPanel.Controls.Add(featuresLabel);

            feedbackPanel = CreatePanel();
            InitializeFeedbackSection();

            contentPanel.Controls.Add(titleLabel, 0, 0);
            contentPanel.Controls.Add(missionPanel, 0, 1);
            contentPanel.Controls.Add(featuresPanel, 0, 2);
            contentPanel.Controls.Add(feedbackPanel, 0, 3);

            mainContainer.Controls.Add(contentPanel);
            this.Controls.Add(mainContainer);
        }

        private Panel CreatePanel()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                Padding = new Padding(10),
                BackColor = Color.FromArgb(35, 35, 35)
            };
        }

        private void InitializeFeedbackSection()
        {
            var feedbackLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.Transparent
            };

            var feedbackTitle = new Label
            {
                Text = "SUBMIT YOUR BATTLE REPORT",
                Font = new Font("Arial Black", 18, FontStyle.Bold),
                ForeColor = doomRed,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 40
            };

            txtName = CreateStyledTextBox("IDENTIFY YOURSELF", false);
            txtEmail = CreateStyledTextBox("COMMUNICATION CHANNEL", false);
            txtFeedback = CreateStyledTextBox("YOUR MESSAGE", true);
            btnSubmit = CreateStyledButton("SUBMIT FEEDBACK");

            feedbackLayout.Controls.Add(feedbackTitle);
            feedbackLayout.Controls.Add(txtName);
            feedbackLayout.Controls.Add(txtEmail);
            feedbackLayout.Controls.Add(txtFeedback);
            feedbackLayout.Controls.Add(btnSubmit);

            feedbackPanel.Controls.Add(feedbackLayout);
        }

        private TextBox CreateStyledTextBox(string placeholder, bool multiline)
        {
            Panel container = new Panel
            {
                Dock = DockStyle.Top,
                Height = multiline ? 100 : 40,
                Margin = new Padding(10),
                Padding = new Padding(2),
                BackColor = Color.FromArgb(60, 10, 10)
            };

            TextBox textBox = new TextBox
            {
                Text = placeholder,
                Font = new Font("Consolas", 12),
                ForeColor = Color.Gray,
                BackColor = Color.FromArgb(20, 20, 20),
                Multiline = multiline,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(5)
            };

            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.White;
                }
                container.BackColor = Color.FromArgb(100, 20, 20);
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
                container.BackColor = Color.FromArgb(60, 10, 10);
            };

            container.Controls.Add(textBox);
            return textBox;
        }

        private Button CreateStyledButton(string text)
        {
            var button = new Button
            {
                Text = text,
                Font = new Font("Arial Black", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = doomRed,
                Dock = DockStyle.Fill,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(10),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 0, 0);
            button.Click += (s, e) => HandleSubmit();

            return button;
        }

        private void InitializeCloseButton()
        {
            btnClose = new Button
            {
                Text = "×",  // Using × symbol for better appearance
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(180, 0, 0),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Cursor = Cursors.Hand,
                TabStop = false
            };

            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 0, 0);

            // Add hover effect
            btnClose.MouseEnter += (s, e) => btnClose.BackColor = Color.FromArgb(220, 0, 0);
            btnClose.MouseLeave += (s, e) => btnClose.BackColor = Color.FromArgb(180, 0, 0);

            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
            btnClose.BringToFront();
        }

        private void HandleSubmit()
        {
            // Get the actual text, ignoring placeholders
            string name = txtName.Text == "IDENTIFY YOURSELF" ? "" : txtName.Text;
            string email = txtEmail.Text == "COMMUNICATION CHANNEL" ? "" : txtEmail.Text;
            string feedback = txtFeedback.Text == "YOUR MESSAGE" ? "" : txtFeedback.Text;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(feedback))
            {
                MessageBox.Show("ALL FIELDS MUST BE FILLED, SLAYER!", "INCOMPLETE DATA",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("FEEDBACK RECEIVED. RIP AND TEAR!", "SUCCESS",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reset fields
            ResetTextBox(txtName, "IDENTIFY YOURSELF");
            ResetTextBox(txtEmail, "COMMUNICATION CHANNEL");
            ResetTextBox(txtFeedback, "YOUR MESSAGE");
        }

        private void ResetTextBox(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (glowIncreasing)
            {
                glowValue += 0.05f;
                if (glowValue >= 1.0f) glowIncreasing = false;
            }
            else
            {
                glowValue -= 0.05f;
                if (glowValue <= 0.0f) glowIncreasing = true;
            }

            foreach (Control control in contentPanel.Controls)
            {
                if (control is Label label && label.Font.Size == 32)
                {
                    label.ForeColor = Color.FromArgb(
                        255,
                        Math.Min(255, 40 + (int)(80 * glowValue)),
                        40);
                    break;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            animationTimer?.Stop();
            animationTimer?.Dispose();
        }
    }
}