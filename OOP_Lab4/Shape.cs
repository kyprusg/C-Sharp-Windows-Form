using System.Collections.Generic;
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

        private const int MIN_SIZE = 16;

        protected Shape(int x, int y, int width, int height, Color color)
        {
            _x = x;
            _y = y;
            _width = Math.Max(width, MIN_SIZE);
            _height = Math.Max(height, MIN_SIZE);
            _color = color;
        }

        internal void SetOwnSelection(bool selected) { _isSelected = selected; }
        public bool GetSelected() { return _isSelected; }
        public virtual void SetSelected(bool selected) { _isSelected = selected; }
        public Color GetColor()
        {
            if (_isSelected)
            {
                return Color.Red;
            }
            return _color;
        }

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

        internal event Action<List<Shape>> Moving;

        public bool Move(int dx, int dy, int maxWidth, int maxHeight)
        {
            List<Shape> plan = new List<Shape>();
            plan.Add(this);
            return MoveTogether(plan, dx, dy, maxWidth, maxHeight);
        }

        // Каждый объект попадает в план сдвига только один раз.
        internal static bool MoveTogether(List<Shape> plan, int dx, int dy, int maxW, int maxH)
        {
            for (int i = 0; i < plan.Count; i++)
            {
                Shape shape = plan[i];
                Rectangle bounds = shape.GetBounds();
                bounds.Offset(dx, dy);
                if (!Fits(bounds, maxW, maxH)) return false;

                Group group = shape as Group;
                if (group != null)
                {
                    for (int j = 0; j < group.GetCount(); j++)
                    {
                        Shape child = group.GetChild(j);
                        if (!plan.Contains(child)) plan.Add(child);
                    }
                }
                if (shape.Moving != null) shape.Moving(plan);
            }

            // Дети группы уже в плане. Их нельзя сдвигать повторно через группу.
            foreach (Shape shape in plan)
                if (!(shape is Group))
                    shape.Translate(dx, dy);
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
            return new Size(Math.Max(MIN_SIZE, _width + delta.Width),
                            Math.Max(MIN_SIZE, _height + delta.Height));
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

        public abstract string GetName();

        internal virtual void Save(TextWriter writer, string indent)
        {
            writer.WriteLine(indent + GetName());
            // У выделенной фигуры сохраняем её настоящий цвет.
            string color = _color.ToArgb().ToString("X8");
            writer.WriteLine(indent + _x + " " + _y + " " + _width + " " + _height + " " + color);
        }

        internal virtual void Load(TextReader reader, ShapeFactory factory)
        {
            string line = reader.ReadLine();
            if (line == null)
                throw new FormatException("Отсутствуют параметры фигуры.");

            char[] separators = { ' ', '\t' };
            string[] fields = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (fields.Length != 5 || fields[4].Length != 8)
            {
                throw new FormatException("Ошибка в записи фигуры " + GetName());
            }

            int x = int.Parse(fields[0]);
            int y = int.Parse(fields[1]);
            int width = int.Parse(fields[2]);
            int height = int.Parse(fields[3]);
            int argb = int.Parse(fields[4], NumberStyles.HexNumber);

            if (width < MIN_SIZE || height < MIN_SIZE)
            {
                throw new FormatException("Слишком маленькая фигура.");
            }

            long right = (long)x + width - width / 2;
            long bottom = (long)y + height - height / 2;
            if (x < width / 2 || y < height / 2 || right > int.MaxValue || bottom > int.MaxValue)
            {
                throw new FormatException("Неверные координаты фигуры.");
            }

            _x = x;
            _y = y;
            _width = width;
            _height = height;
            _color = Color.FromArgb(argb);
        }
    }
}
