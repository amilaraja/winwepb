using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Winwebp.Controls
{
    public class ModernComboBox : ComboBox
    {
        public Color BorderColor { get; set; } = Color.FromArgb(200, 200, 200);
        public Color ArrowColor { get; set; } = Color.FromArgb(100, 100, 100);
        public int BorderRadius { get; set; } = 6;

        public ModernComboBox()
        {
            SetStyle(ControlStyles.UserPaint, true);
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            Font = new Font("Segoe UI", 10);
            ItemHeight = 28;
            BackColor = Color.White;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bgColor = isSelected ? Color.FromArgb(232, 245, 233) : Color.White;
            Color textColor = Color.FromArgb(60, 60, 60);

            using var bgBrush = new SolidBrush(bgColor);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);

            using var textBrush = new SolidBrush(textColor);
            using var font = new Font("Segoe UI", 10);
            var textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
            var format = new StringFormat { LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(Items[e.Index]?.ToString() ?? "", font, textBrush, textRect, format);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            // Background
            using var bgPath = CreateRoundedRectangle(rect, BorderRadius);
            using var bgBrush = new SolidBrush(BackColor);
            e.Graphics.FillPath(bgBrush, bgPath);

            // Border
            using var borderPen = new Pen(BorderColor, 1);
            e.Graphics.DrawPath(borderPen, bgPath);

            // Selected text
            if (SelectedIndex >= 0)
            {
                using var textBrush = new SolidBrush(ForeColor);
                var textRect = new Rectangle(8, 0, Width - 30, Height);
                var format = new StringFormat { LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(Items[SelectedIndex]?.ToString() ?? "", Font, textBrush, textRect, format);
            }

            // Arrow
            int arrowX = Width - 20;
            int arrowY = Height / 2 - 2;
            using var arrowPen = new Pen(ArrowColor, 2);
            e.Graphics.DrawLine(arrowPen, arrowX, arrowY, arrowX + 5, arrowY + 5);
            e.Graphics.DrawLine(arrowPen, arrowX + 5, arrowY + 5, arrowX + 10, arrowY);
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
    }
}
