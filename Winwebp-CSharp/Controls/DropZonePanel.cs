using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Winwebp.Controls
{
    public class DropZonePanel : Panel
    {
        public int BorderRadius { get; set; } = 12;
        public Color BorderColor { get; set; } = Color.FromArgb(180, 200, 180);
        public Color HoverBorderColor { get; set; } = Color.FromArgb(76, 175, 80);
        public Color PanelColor { get; set; } = Color.FromArgb(240, 248, 240);
        public string MainText { get; set; } = "Drag images here or click to import.";
        public string SubText { get; set; } = "Supported: PNG, JPG, GIF, BMP, TIFF";

        private bool _hovering;

        public DropZonePanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            AllowDrop = true;
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new Rectangle(4, 4, Width - 9, Height - 9);

            // Background
            using var bgPath = CreateRoundedRectangle(rect, BorderRadius);
            using var bgBrush = new SolidBrush(PanelColor);
            e.Graphics.FillPath(bgBrush, bgPath);

            // Dashed border
            Color currentBorderColor = _hovering ? HoverBorderColor : BorderColor;
            using var borderPen = new Pen(currentBorderColor, 2)
            {
                DashStyle = DashStyle.Dash,
                DashPattern = new float[] { 6, 4 }
            };
            e.Graphics.DrawPath(borderPen, bgPath);

            // Draw leaf icon
            DrawLeafIcon(e.Graphics, Width / 2, Height / 2 - 30, _hovering ? HoverBorderColor : Color.FromArgb(150, 180, 150));

            // Main text
            using var mainFont = new Font("Segoe UI", 11);
            using var mainBrush = new SolidBrush(Color.FromArgb(100, 120, 100));
            var mainSize = e.Graphics.MeasureString(MainText, mainFont);
            e.Graphics.DrawString(MainText, mainFont, mainBrush,
                (Width - mainSize.Width) / 2, Height / 2 + 5);

            // Sub text
            using var subFont = new Font("Segoe UI", 9);
            using var subBrush = new SolidBrush(Color.FromArgb(140, 160, 140));
            var subSize = e.Graphics.MeasureString(SubText, subFont);
            e.Graphics.DrawString(SubText, subFont, subBrush,
                (Width - subSize.Width) / 2, Height / 2 + 28);
        }

        private void DrawLeafIcon(Graphics g, int centerX, int centerY, Color color)
        {
            using var pen = new Pen(color, 2);

            // Simple leaf outline
            var leafPath = new GraphicsPath();

            // Draw a simple stylized leaf
            int size = 24;
            int x = centerX - size / 2;
            int y = centerY - size / 2;

            // Leaf shape using bezier curves
            leafPath.AddBezier(
                x + size / 2, y,              // Start top
                x + size, y + size / 3,       // Control 1
                x + size, y + size * 2 / 3,   // Control 2
                x + size / 2, y + size);      // End bottom

            leafPath.AddBezier(
                x + size / 2, y + size,       // Start bottom
                x, y + size * 2 / 3,          // Control 1
                x, y + size / 3,              // Control 2
                x + size / 2, y);             // End top

            g.DrawPath(pen, leafPath);

            // Center vein
            g.DrawLine(pen, x + size / 2, y + 4, x + size / 2, y + size - 4);

            leafPath.Dispose();
        }

        protected override void OnDragEnter(DragEventArgs e)
        {
            base.OnDragEnter(e);
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            {
                e.Effect = DragDropEffects.Copy;
                _hovering = true;
                Invalidate();
            }
        }

        protected override void OnDragLeave(EventArgs e)
        {
            base.OnDragLeave(e);
            _hovering = false;
            Invalidate();
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            base.OnDragDrop(e);
            _hovering = false;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovering = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovering = false;
            Invalidate();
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
