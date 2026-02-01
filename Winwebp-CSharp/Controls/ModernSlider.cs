using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Winwebp.Controls
{
    public class ModernSlider : Control
    {
        private int _value = 80;
        private int _minimum = 1;
        private int _maximum = 100;
        private bool _dragging;

        public event EventHandler? ValueChanged;

        public int Value
        {
            get => _value;
            set
            {
                int clamped = Math.Max(_minimum, Math.Min(_maximum, value));
                if (_value != clamped)
                {
                    _value = clamped;
                    Invalidate();
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public int Minimum
        {
            get => _minimum;
            set { _minimum = value; Invalidate(); }
        }

        public int Maximum
        {
            get => _maximum;
            set { _maximum = value; Invalidate(); }
        }

        public Color TrackColor { get; set; } = Color.FromArgb(230, 230, 230);
        public Color FillColor { get; set; } = Color.FromArgb(76, 175, 80);
        public Color ThumbColor { get; set; } = Color.White;
        public bool ShowThumb { get; set; } = false; // The design doesn't show a thumb

        public ModernSlider()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            Size = new Size(200, 8);
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int trackHeight = Height;
            int radius = trackHeight / 2;
            var trackRect = new Rectangle(0, 0, Width - 1, trackHeight - 1);

            // Background track
            using var trackPath = CreateRoundedRectangle(trackRect, radius);
            using var trackBrush = new SolidBrush(TrackColor);
            e.Graphics.FillPath(trackBrush, trackPath);

            // Filled portion
            float percentage = (float)(_value - _minimum) / (_maximum - _minimum);
            int fillWidth = (int)((Width - 1) * percentage);

            if (fillWidth > 0)
            {
                var fillRect = new Rectangle(0, 0, fillWidth, trackHeight - 1);
                using var fillPath = CreateRoundedRectangle(fillRect, radius);
                using var fillBrush = new SolidBrush(FillColor);
                e.Graphics.FillPath(fillBrush, fillPath);
            }

            // Optional thumb
            if (ShowThumb)
            {
                int thumbSize = trackHeight + 8;
                int thumbX = (int)((Width - thumbSize) * percentage);
                var thumbRect = new Rectangle(thumbX, (Height - thumbSize) / 2, thumbSize, thumbSize);

                using var thumbBrush = new SolidBrush(ThumbColor);
                e.Graphics.FillEllipse(thumbBrush, thumbRect);

                using var shadowPen = new Pen(Color.FromArgb(50, 0, 0, 0), 1);
                e.Graphics.DrawEllipse(shadowPen, thumbRect);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _dragging = true;
            UpdateValueFromMouse(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
            {
                UpdateValueFromMouse(e.X);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
        }

        private void UpdateValueFromMouse(int x)
        {
            float percentage = Math.Max(0, Math.Min(1, (float)x / Width));
            Value = (int)(_minimum + percentage * (_maximum - _minimum));
        }

        private GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;

            if (diameter > rect.Width)
            {
                diameter = rect.Width;
                radius = diameter / 2;
            }

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
