using System;
using System.Drawing;
using System.IO;

namespace OOP_Lab4_VisualEditor
{
    internal abstract class ShapeFactory
    {
        internal abstract Shape CreateShape(string tag, int x, int y, Color color);

        internal Shape ReadShape(TextReader reader)
        {
            string tag = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(tag))
                throw new FormatException("Отсутствует тип фигуры.");

            Shape shape = CreateShape(tag.Trim(), 0, 0, Color.Empty);
            shape.Load(reader, this);
            return shape;
        }
    }
}
