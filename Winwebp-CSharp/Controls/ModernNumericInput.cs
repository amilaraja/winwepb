using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Winwebp.Controls
{
    public class ModernNumericInput : Control
    {
        private int _value = 1920;
        private int _minimum = 1;
        private int _maximum = 10000;
        private TextBox? _textBox;

        public event EventHandler? ValueChanged;

        public int Value
        {
            get => _value;
            set
            {
                int clamped = Math.Max(_minimum, Math.Min(_maximum, value));
                bool changed = _value != clamped;
                _value = clamped;
                if (_textBox != null && _textBox.Text != _value.ToString())
                    _textBox.Text = _value.ToString();
                if (changed)
                    ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public int Minimum
        {
            get => _minimum;
            set { _minimum = value; }
        }

        public int Maximum
        {
            get => _maximum;
            set { _maximum = value; }
        }

        public Color BorderColor { get; set; } = Color.FromArgb(200, 200, 200);
        public int BorderRadius { get; set; } = 6;

        public ModernNumericInput()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            Size = new Size(80, 32);
            BackColor = Color.White;

            _textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10),
                TextAlign = HorizontalAlignment.Right,
                BackColor = Color.White
            };
            _textBox.Text = _value.ToString();
            _textBox.TextChanged += OnTextBoxChanged;
            _textBox.KeyPress += OnTextBoxKeyPress;

            Controls.Add(_textBox);

            // Position textbox after adding to controls
            _textBox.Location = new Point(8, (Height - _textBox.Height) / 2);
            _textBox.Width = Width - 16;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_textBox != null)
            {
                _textBox.Location = new Point(8, (Height - _textBox.Height) / 2);
                _textBox.Width = Width - 16;
            }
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
        }

        private void OnTextBoxChanged(object? sender, EventArgs e)
        {
            if (_textBox != null && int.TryParse(_textBox.Text, out int newValue))
            {
                _value = Math.Max(_minimum, Math.Min(_maximum, newValue));
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void OnTextBoxKeyPress(object? sender, KeyPressEventArgs e)
        {
            // Only allow digits and control characters
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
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
