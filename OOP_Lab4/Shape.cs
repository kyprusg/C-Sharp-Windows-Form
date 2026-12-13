using System;
using System.Drawing;
using System.Globalization;
using System.IO;

namespace OOP_Lab4_VisualEditor
{
    public abstract class Shape
    {
        private int _x;
        private int _y;
        private int _width;
        private int _height;
        private Color _color;
        private bool _isSelected;

        private const int MinSize = 16;

        protected Shape(int x, int y, int width, int height, Color color)
        {
            _x = x;
            _y = y;
            _width = Math.Max(width, MinSize);
            _height = Math.Max(height, MinSize);
            _color = color;
        }

        public bool GetSelected() { return _isSelected; }
        public virtual void SetSelected(bool selected) { _isSelected = selected; }
        public Color GetColor() { return _isSelected ? Color.Red : _color; }
        public virtual void SetColor(Color color) { _color = color; }

        protected int GetX() { return _x; }
        protected int GetY() { return _y; }
        protected int GetWidth() { return _width; }
        protected int GetHeight() { return _height; }
        protected int GetLeft() { return _x - _width / 2; }
        protected int GetRight() { return GetLeft() + _width; }
        protected int GetTop() { return _y - _height / 2; }
        protected int GetBottom() { return GetTop() + _height; }

        internal virtual Rectangle GetBounds()
        {
            return new Rectangle(GetLeft(), GetTop(), _width, _height);
        }

        private static bool Fits(Rectangle bounds, int maxWidth, int maxHeight)
        {
            return bounds.Left >= 0 && bounds.Top >= 0 &&
                   bounds.Right <= maxWidth && bounds.Bottom <= maxHeight;
        }

        public bool Move(int dx, int dy, int maxWidth, int maxHeight)
        {
            Rectangle bounds = GetBounds();
            bounds.Offset(dx, dy);
            if (!Fits(bounds, maxWidth, maxHeight))
                return false;

            Translate(dx, dy);
            return true;
        }

        // Сдвиг без повторной проверки: Move уже проверил общий прямоугольник.
        internal virtual void Translate(int dx, int dy)
        {
            _x += dx;
            _y += dy;
        }

        public void ClampToBounds(int maxWidth, int maxHeight)
        {
            Rectangle bounds = GetBounds();
            int left = Math.Max(0, Math.Min(bounds.Left, maxWidth - bounds.Width));
            int top = Math.Max(0, Math.Min(bounds.Top, maxHeight - bounds.Height));
            Translate(left - bounds.Left, top - bounds.Top);
        }

        public bool Resize(int dw, int dh, int maxWidth, int maxHeight)
        {
            if (!CanResize(dw, dh, maxWidth, maxHeight))
                return false;

            ApplyResize(dw, dh);
            return true;
        }

        protected virtual Size GetResizeDelta(int dw, int dh)
        {
            return new Size(dw, dh);
        }

        private Size GetResizedSize(int dw, int dh)
        {
            Size delta = GetResizeDelta(dw, dh);
            return new Size(Math.Max(MinSize, _width + delta.Width),
                            Math.Max(MinSize, _height + delta.Height));
        }

        internal virtual bool CanResize(int dw, int dh, int maxWidth, int maxHeight)
        {
            Size size = GetResizedSize(dw, dh);
            Rectangle bounds = new Rectangle(_x - size.Width / 2, _y - size.Height / 2,
                                             size.Width, size.Height);
            return Fits(bounds, maxWidth, maxHeight);
        }

        internal virtual void ApplyResize(int dw, int dh)
        {
            Size size = GetResizedSize(dw, dh);
            _width = size.Width;
            _height = size.Height;
        }

        public void Draw(Graphics graphics) { DrawShape(graphics); }
        protected abstract void DrawShape(Graphics graphics);
        public abstract bool Contains(int px, int py);

        internal abstract string FileTag { get; }

        internal virtual void Save(TextWriter writer, string indent)
        {
            writer.WriteLine(indent + FileTag);
            // Сохраняем исходный цвет фигур, даже когда выделение подсвечивает их красным.
            writer.WriteLine(indent + string.Format(CultureInfo.InvariantCulture,
                "{0} {1} {2} {3} {4:X8}", _x, _y, _width, _height, _color.ToArgb()));
        }

        internal virtual void Load(TextReader reader, ShapeFactory factory)
        {
            string line = reader.ReadLine();
            if (line == null)
                throw new FormatException("Отсутствуют параметры фигуры.");

            string[] fields = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int x, y, width, height, argb;
            if (fields.Length != 5 ||
                !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out x) ||
                !int.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out y) ||
                !int.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out width) ||
                !int.TryParse(fields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out height) ||
                fields[4].Length != 8 ||
                !int.TryParse(fields[4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out argb) ||
                width < MinSize || height < MinSize ||
                x < width / 2 || y < height / 2 ||
                (long)x + width - width / 2 > int.MaxValue ||
                (long)y + height - height / 2 > int.MaxValue)
                throw new FormatException("Некорректные параметры фигуры " + FileTag + ".");

            _x = x;
            _y = y;
            _width = width;
            _height = height;
            _color = Color.FromArgb(argb);
        }
    }
}
