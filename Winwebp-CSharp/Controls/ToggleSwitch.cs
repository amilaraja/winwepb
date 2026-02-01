using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Winwebp.Controls
{
    public class ToggleSwitch : Control
    {
        private bool _checked;
        private float _animationProgress = 0f;
        private readonly Timer _animationTimer;

        public event EventHandler? CheckedChanged;

        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    _animationTimer.Start();
                    CheckedChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public Color OnColor { get; set; } = Color.FromArgb(76, 175, 80);
        public Color OffColor { get; set; } = Color.FromArgb(189, 189, 189);

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            Size = new Size(44, 24);
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;

            _animationTimer = new Timer { Interval = 16 };
            _animationTimer.Tick += (s, e) =>
            {
                float target = _checked ? 1f : 0f;
                float step = 0.15f;

                if (Math.Abs(_animationProgress - target) < step)
                {
                    _animationProgress = target;
                    _animationTimer.Stop();
                }
                else
                {
                    _animationProgress += _checked ? step : -step;
                }
                Invalidate();
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = Height / 2;

            // Background track
            Color trackColor = InterpolateColor(OffColor, OnColor, _animationProgress);
            using var trackBrush = new SolidBrush(trackColor);
            using var trackPath = CreateRoundedRectangle(rect, radius);
            e.Graphics.FillPath(trackBrush, trackPath);

            // Thumb (the circle)
            int thumbSize = Height - 6;
            int thumbX = (int)(3 + (Width - thumbSize - 6) * _animationProgress);
            var thumbRect = new Rectangle(thumbX, 3, thumbSize, thumbSize);

            using var thumbBrush = new SolidBrush(Color.White);
            e.Graphics.FillEllipse(thumbBrush, thumbRect);

            // Subtle shadow on thumb
            using var shadowPen = new Pen(Color.FromArgb(30, 0, 0, 0), 1);
            e.Graphics.DrawEllipse(shadowPen, thumbRect);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            Checked = !Checked;
        }

        private Color InterpolateColor(Color from, Color to, float progress)
        {
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * progress),
                (int)(from.G + (to.G - from.G) * progress),
                (int)(from.B + (to.B - from.B) * progress));
        }

        private GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
