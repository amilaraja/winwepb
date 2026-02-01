using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Winwebp.Controls
{
    public class ModernRadioButton : Control
    {
        private bool _checked;

        public event EventHandler? CheckedChanged;

        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    CheckedChanged?.Invoke(this, EventArgs.Empty);

                    // Uncheck siblings
                    if (_checked && Parent != null)
                    {
                        foreach (Control c in Parent.Controls)
                        {
                            if (c is ModernRadioButton rb && rb != this)
                            {
                                rb._checked = false;
                                rb.Invalidate();
                            }
                        }
                    }
                }
            }
        }

        public Color CheckedColor { get; set; } = Color.FromArgb(76, 175, 80);
        public Color UncheckedColor { get; set; } = Color.FromArgb(200, 200, 200);

        public ModernRadioButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            Size = new Size(180, 24);
            Font = new Font("Segoe UI", 10);
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int circleSize = 18;
            int circleY = (Height - circleSize) / 2;

            // Outer circle
            var outerRect = new Rectangle(0, circleY, circleSize, circleSize);
            using var outerPen = new Pen(_checked ? CheckedColor : UncheckedColor, 2);
            e.Graphics.DrawEllipse(outerPen, outerRect);

            // Inner filled circle (when checked)
            if (_checked)
            {
                int innerSize = 10;
                int innerOffset = (circleSize - innerSize) / 2;
                var innerRect = new Rectangle(innerOffset, circleY + innerOffset, innerSize, innerSize);
                using var innerBrush = new SolidBrush(CheckedColor);
                e.Graphics.FillEllipse(innerBrush, innerRect);
            }

            // Text
            using var textBrush = new SolidBrush(Color.FromArgb(60, 60, 60));
            var textRect = new Rectangle(circleSize + 8, 0, Width - circleSize - 8, Height);
            var format = new StringFormat { LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(Text, Font, textBrush, textRect, format);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            Checked = true;
        }
    }
}
