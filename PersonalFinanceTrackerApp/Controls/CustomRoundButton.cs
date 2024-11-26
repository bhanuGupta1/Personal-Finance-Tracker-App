using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PersonalFinanceTrackerApp.Controls
{
    public class CustomRoundButton : Button
    {
        private Color _backgroundColor;
        private bool _isHovered;

        public CustomRoundButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Size = new Size(40, 40);
            BackColor = Color.FromArgb(60, 60, 60);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            _backgroundColor = BackColor;

            MouseEnter += (s, e) =>
            {
                _isHovered = true;
                Invalidate();
            };
            MouseLeave += (s, e) =>
            {
                _isHovered = false;
                Invalidate();
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (var path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, Width - 1, Height - 1);
                this.Region = new Region(path);

                // Create gradient brush for background
                using (var brush = new LinearGradientBrush(
                    ClientRectangle,
                    _isHovered ? ControlPaint.Light(_backgroundColor, 0.2f) : _backgroundColor,
                    _isHovered ? ControlPaint.Light(_backgroundColor, 0.4f) : ControlPaint.Dark(_backgroundColor, 0.1f),
                    45f))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Draw glow effect when hovered
                if (_isHovered)
                {
                    for (int i = 3; i > 0; i--)
                    {
                        using (var pen = new Pen(Color.FromArgb(40 - i * 10, Color.White), i))
                        {
                            e.Graphics.DrawEllipse(pen, i, i, Width - 1 - i * 2, Height - 1 - i * 2);
                        }
                    }
                }

                // Draw text with shadow
                using (var shadowBrush = new SolidBrush(Color.FromArgb(50, Color.Black)))
                {
                    var shadowRect = ClientRectangle;
                    shadowRect.Offset(1, 1);
                    TextRenderer.DrawText(e.Graphics, Text, Font, shadowRect, Color.FromArgb(50, Color.Black),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        public override Color BackColor
        {
            get => _backgroundColor;
            set
            {
                _backgroundColor = value;
                Invalidate();
            }
        }
    }
}