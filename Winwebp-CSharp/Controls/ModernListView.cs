using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Winwebp.Controls
{
    public class ModernListView : ListView
    {
        public Color HeaderBackColor { get; set; } = Color.FromArgb(245, 250, 245);
        public Color HeaderForeColor { get; set; } = Color.FromArgb(80, 100, 80);
        public Color RowAlternateColor { get; set; } = Color.FromArgb(250, 255, 250);
        public Color SuccessColor { get; set; } = Color.FromArgb(76, 175, 80);
        public Color FailColor { get; set; } = Color.FromArgb(244, 67, 54);

        public ModernListView()
        {
            OwnerDraw = true;
            View = View.Details;
            FullRowSelect = true;
            BorderStyle = BorderStyle.None;
            HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Font = new Font("Segoe UI", 10);
            GridLines = false;

            DrawColumnHeader += OnDrawColumnHeader;
            DrawItem += OnDrawItem;
            DrawSubItem += OnDrawSubItem;
        }

        private void OnDrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Header background
            using var bgBrush = new SolidBrush(HeaderBackColor);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);

            // Header text
            using var textBrush = new SolidBrush(HeaderForeColor);
            using var font = new Font("Segoe UI", 9, FontStyle.Bold);
            var format = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Alignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter
            };
            var textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
            e.Graphics.DrawString(e.Header?.Text ?? "", font, textBrush, textRect, format);

            // Bottom border
            using var borderPen = new Pen(Color.FromArgb(220, 230, 220));
            e.Graphics.DrawLine(borderPen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }

        private void OnDrawItem(object? sender, DrawListViewItemEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Alternating row colors
            Color bgColor = e.ItemIndex % 2 == 0 ? Color.White : RowAlternateColor;

            if (e.Item.Selected)
            {
                bgColor = Color.FromArgb(232, 245, 233);
            }

            using var bgBrush = new SolidBrush(bgColor);
            e.Graphics.FillRectangle(bgBrush, e.Bounds);
        }

        private void OnDrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
        {
            if (e.Item == null || e.SubItem == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Check if this is the status column (last column)
            bool isStatusColumn = e.ColumnIndex == Columns.Count - 1;

            var format = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Alignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter
            };

            var textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);

            if (isStatusColumn && e.SubItem.Text == "Saved")
            {
                // Draw checkmark icon
                DrawCheckmark(e.Graphics, e.Bounds.X + 8, e.Bounds.Y + (e.Bounds.Height - 16) / 2, SuccessColor);

                // Draw "Saved" text
                using var textBrush = new SolidBrush(SuccessColor);
                var savedRect = new Rectangle(e.Bounds.X + 28, e.Bounds.Y, e.Bounds.Width - 28, e.Bounds.Height);
                e.Graphics.DrawString("Saved", Font, textBrush, savedRect, format);
            }
            else if (isStatusColumn && e.SubItem.Text == "Failed")
            {
                using var textBrush = new SolidBrush(FailColor);
                e.Graphics.DrawString(e.SubItem.Text, Font, textBrush, textRect, format);
            }
            else
            {
                Color textColor = Color.FromArgb(60, 60, 60);
                using var textBrush = new SolidBrush(textColor);
                e.Graphics.DrawString(e.SubItem.Text, Font, textBrush, textRect, format);
            }
        }

        private void DrawCheckmark(Graphics g, int x, int y, Color color)
        {
            using var pen = new Pen(color, 2);
            // Draw a checkmark
            g.DrawLine(pen, x + 2, y + 8, x + 6, y + 12);
            g.DrawLine(pen, x + 6, y + 12, x + 14, y + 4);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }
    }
}
