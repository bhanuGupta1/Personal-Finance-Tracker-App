using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

namespace PersonalFinanceTrackerApp.Controls
{
    public class CustomCalendar : Panel
    {
        private readonly string[] DayNames = { "M", "T", "W", "T", "F", "S", "S" };
        private readonly Font HeaderFont = new Font("Segoe UI", 14, FontStyle.Bold);
        private readonly Font DayFont = new Font("Segoe UI", 10);
        private readonly Font DateFont = new Font("Segoe UI", 12);
        private readonly Color HighlightColor = Color.FromArgb(76, 217, 100);
        private readonly List<DateTime> highlightedDates = new List<DateTime>();
        private Button btnPrev;
        private Button btnNext;
        private Label lblMonthYear;

        public DateTime CurrentMonth { get; private set; }

        public CustomCalendar()
        {
            this.BackColor = Color.FromArgb(28, 28, 28);
            this.Padding = new Padding(15);
            this.Size = new Size(300, 350);
            CurrentMonth = DateTime.Now;

            InitializeControls();
            this.Paint += CustomCalendar_Paint;
        }

        private void InitializeControls()
        {
            // Navigation buttons
            btnPrev = new Button
            {
                Text = "←",
                FlatStyle = FlatStyle.Flat,
                Size = new Size(30, 30),
                Location = new Point(15, 15),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 40, 40),
                Cursor = Cursors.Hand
            };
            btnPrev.FlatAppearance.BorderSize = 0;
            btnPrev.Click += (s, e) => NavigateMonth(-1);

            btnNext = new Button
            {
                Text = "→",
                FlatStyle = FlatStyle.Flat,
                Size = new Size(30, 30),
                Location = new Point(Width - 45, 15),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 40, 40),
                Cursor = Cursors.Hand
            };
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.Click += (s, e) => NavigateMonth(1);

            this.Controls.Add(btnPrev);
            this.Controls.Add(btnNext);

            // Initialize and update the month year label
            UpdateMonthYearLabel();
        }

        private void UpdateMonthYearLabel()
        {
            if (lblMonthYear == null)
            {
                lblMonthYear = new Label
                {
                    Font = HeaderFont,
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false,
                    Size = new Size(200, 30)
                };
                this.Controls.Add(lblMonthYear);
            }

            lblMonthYear.Text = CurrentMonth.ToString("MMMM yyyy");
            lblMonthYear.Location = new Point((Width - lblMonthYear.Width) / 2, 15);
        }

