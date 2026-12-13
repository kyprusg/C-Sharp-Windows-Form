using System;
using System.Drawing;

namespace OOP_Lab4_VisualEditor
{
    internal sealed class EditorShapeFactory : ShapeFactory
    {
        internal override Shape CreateShape(string tag, int x, int y, Color color)
        {
            switch (tag)
            {
                case nameof(ShapeType.Circle): return new CircleShape(x, y, 70, color);
                case nameof(ShapeType.Square): return new SquareShape(x, y, 70, color);
                case nameof(ShapeType.Ellipse): return new EllipseShape(x, y, 90, 55, color);
                case nameof(ShapeType.Rectangle): return new RectangleShape(x, y, 90, 55, color);
                case nameof(ShapeType.Triangle): return new TriangleShape(x, y, 80, 70, color);
                case nameof(ShapeType.Line): return new LineShape(x, y, 80, 60, color);
                case Group.Tag: return new Group();
                default: throw new FormatException("Неизвестный тип объекта: " + tag);
            }
        }
    }
}
