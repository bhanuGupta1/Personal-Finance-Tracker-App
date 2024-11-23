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

        public void HighlightDates(IEnumerable<DateTime> dates)
        {
            highlightedDates.Clear();
            highlightedDates.AddRange(dates);
            this.Invalidate();
        }

        private void NavigateMonth(int months)
        {
            CurrentMonth = CurrentMonth.AddMonths(months);
            UpdateMonthYearLabel();
            this.Invalidate();
        }

        private void CustomCalendar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw day names
            int dayWidth = (Width - 40) / 7;
            int startY = 60;

            for (int i = 0; i < DayNames.Length; i++)
            {
                using (var brush = new SolidBrush(Color.FromArgb(150, 150, 150)))
                {
                    g.DrawString(DayNames[i], DayFont, brush,
                        20 + (i * dayWidth) + (dayWidth / 2) - 5, startY);
                }
            }

            // Calculate first day of month
            DateTime firstDay = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
            int offset = ((int)firstDay.DayOfWeek + 6) % 7; // Monday = 0

            // Draw dates
            int day = 1;
            int maxDays = DateTime.DaysInMonth(CurrentMonth.Year, CurrentMonth.Month);

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 7; col++)
                {
                    int x = 20 + (col * dayWidth);
                    int y = startY + 30 + (row * 30);

                    if (row == 0 && col < offset || day > maxDays)
                        continue;

                    DateTime currentDate = new DateTime(CurrentMonth.Year, CurrentMonth.Month, day);

                    // Calendar Improvements - Highlight Today
                    if (currentDate.Date == DateTime.Today)
                    {
                        using (var brush = new SolidBrush(HighlightColor)) // Use your accentGreen
                        {
                            g.FillEllipse(brush, x - 2, y - 2, 24, 24); // Highlight today's date
                        }
                    }

                    // Calendar Improvements - Highlight Custom Dates
                    if (highlightedDates.Contains(currentDate.Date))
                    {
                        using (var brush = new SolidBrush(Color.FromArgb(60, HighlightColor)))
                        {
                            g.FillEllipse(brush, x - 2, y - 2, 24, 24); // Highlight custom dates
                        }
                    }

                    // Draw the date number
                    using (var brush = new SolidBrush(highlightedDates.Contains(currentDate.Date) || currentDate.Date == DateTime.Today
                        ? Color.White
                        : Color.FromArgb(200, 200, 200)))
                    {
                        g.DrawString(day.ToString(), DateFont, brush, x, y);
                    }

                    day++;
                }
            }
        }


        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (btnNext != null)
                btnNext.Location = new Point(Width - 45, 15);
            UpdateMonthYearLabel();
        }
    }
}