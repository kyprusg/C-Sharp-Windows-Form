using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace OOP_Lab4_VisualEditor
{
    internal class Arrow
    {
        private Shape _from;
        private Shape _to;

        private Arrow(Shape from, Shape to)
        {
            _from = from;
            _to = to;
            _from.Moving += OnMoving;
        }

        private void OnMoving(List<Shape> plan)
        {
            if (!plan.Contains(_to))
                plan.Add(_to);
        }

        internal static bool Connect(List<Arrow> arrows, Shape from, Shape to)
        {
            if (from == to) return false;
            foreach (Arrow arrow in arrows)
                if (arrow._from == from && arrow._to == to)
                    return false;

            arrows.Add(new Arrow(from, to));
            return true;
        }

        internal static void RemoveMissing(List<Arrow> arrows, List<Shape> objects)
        {
            for (int i = arrows.Count - 1; i >= 0; i--)
            {
                Arrow arrow = arrows[i];
                if (!objects.Contains(arrow._from) || !objects.Contains(arrow._to))
                {
                    arrow._from.Moving -= arrow.OnMoving;
                    arrows.RemoveAt(i);
                }
            }
        }

        private Point Center(Shape shape)
        {
            Rectangle r = shape.GetBounds();
            return new Point(r.Left + r.Width / 2, r.Top + r.Height / 2);
        }

        internal void Draw(Graphics graphics)
        {
            Point a = Center(_from);
            Point b = Center(_to);
            using (Pen pen = new Pen(Color.MidnightBlue, 2))
            using (AdjustableArrowCap cap = new AdjustableArrowCap(5, 6))
            {
                pen.CustomEndCap = cap;
                if (a == b)
                    graphics.DrawArc(pen, a.X - 14, a.Y - 14, 28, 28, 30, 290);
                else
                    graphics.DrawLine(pen, a, b);
            }
        }

        // Индексы действуют только для этого файла.
        internal static void Save(TextWriter writer, List<Arrow> arrows, List<Shape> objects)
        {
            writer.WriteLine("Arrows " + arrows.Count);
            foreach (Arrow arrow in arrows)
                writer.WriteLine(objects.IndexOf(arrow._from) + " " + objects.IndexOf(arrow._to));
        }

        internal static List<Arrow> Load(TextReader reader, List<Shape> objects)
        {
            List<Arrow> arrows = new List<Arrow>();
            string line = reader.ReadLine();
            if (line == null) return arrows;

            int count;
            if (!line.StartsWith("Arrows ") || !int.TryParse(line.Substring(7), out count) || count < 0)
                throw new FormatException("Неверное количество стрелок.");

            for (int i = 0; i < count; i++)
            {
                line = reader.ReadLine();
                if (line == null) throw new FormatException("Отсутствует стрелка.");
                string[] pair = line.Split(' ');
                int a, b;
                if (pair.Length != 2 || !int.TryParse(pair[0], out a) ||
                    !int.TryParse(pair[1], out b) || a < 0 || b < 0 ||
                    a >= objects.Count || b >= objects.Count ||
                    !Connect(arrows, objects[a], objects[b]))
                    throw new FormatException("Неверная связь между объектами.");
            }
            return arrows;
        }
    }
}
