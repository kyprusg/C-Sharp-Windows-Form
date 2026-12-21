using System;
using System.Drawing;

namespace OOP_Lab4_VisualEditor
{
    internal abstract class ShapeFactory
    {
        public abstract Shape CreateShape(string tag, int x, int y, Color color);
    }
}
