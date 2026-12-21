using OOP_Lab4_VisualEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Lab4
{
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
