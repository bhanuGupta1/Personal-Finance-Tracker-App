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

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(feedback))
            {
                MessageBox.Show("Please fill out all fields before submitting.", "Incomplete Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Thank you, {name}! Your feedback has been submitted.", "Feedback Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear feedback fields
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtFeedback.Text = string.Empty;
        }
    }
}
