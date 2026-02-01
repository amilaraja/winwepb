using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Winwebp.Controls
{
    public class RoundedPanel : Panel
    {
        public int BorderRadius { get; set; } = 16;
        public Color PanelColor { get; set; } = Color.White;
        public bool ShowShadow { get; set; } = true;
        public int ShadowDepth { get; set; } = 8;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            Padding = new Padding(16);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(
                ShowShadow ? ShadowDepth / 2 : 0,
                ShowShadow ? ShadowDepth / 2 : 0,
                Width - (ShowShadow ? ShadowDepth : 1),
                Height - (ShowShadow ? ShadowDepth : 1));

            // Shadow
            if (ShowShadow)
            {
                for (int i = ShadowDepth; i > 0; i--)
                {
                    var shadowRect = new Rectangle(
                        rect.X + i / 2,
                        rect.Y + i / 2,
                        rect.Width,
                        rect.Height);

                    int alpha = (int)(20 * ((float)(ShadowDepth - i) / ShadowDepth));
                    using var shadowPath = CreateRoundedRectangle(shadowRect, BorderRadius);
                    using var shadowBrush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0));
                    e.Graphics.FillPath(shadowBrush, shadowPath);
                }
            }

            // Main panel
            using var panelPath = CreateRoundedRectangle(rect, BorderRadius);
            using var panelBrush = new SolidBrush(PanelColor);
            e.Graphics.FillPath(panelBrush, panelPath);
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
