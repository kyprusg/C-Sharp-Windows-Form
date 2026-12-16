using System;
using System.Drawing;
using System.IO;

namespace OOP_Lab4_VisualEditor
{
    internal abstract class ShapeFactory
    {
        public abstract Shape CreateShape(string tag, int x, int y, Color color);

        public Shape ReadShape(TextReader reader)
        {
            string tag = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(tag))
                throw new FormatException("Отсутствует тип фигуры.");

            // Сначала создаём объект, затем читаем его параметры.
            tag = tag.Trim();
            Shape shape = CreateShape(tag, 0, 0, Color.Empty);
            shape.Load(reader, this);
            return shape;
        }
    }

    // Здесь выбираем конструктор по названию фигуры.
    internal class EditorShapeFactory : ShapeFactory
    {
        public override Shape CreateShape(string tag, int x, int y, Color color)
        {
            switch (tag)
            {
                case "Circle":
                    return new CircleShape(x, y, 70, color);
                case "Square":
                    return new SquareShape(x, y, 70, color);
                case "Ellipse":
                    return new EllipseShape(x, y, 90, 55, color);
                case "Rectangle":
                    return new RectangleShape(x, y, 90, 55, color);
                case "Triangle":
                    return new TriangleShape(x, y, 80, 70, color);
                case "Line":
                    return new LineShape(x, y, 80, 60, color);
                case "Group":
                    return new Group();
                default:
                    throw new FormatException("Неизвестный тип объекта: " + tag);
            }
        }
    }
}
