using System;
using System.Drawing;
using System.IO;

namespace OOP_Lab4_VisualEditor
{
    internal class Group : Shape
    {
        private ShapeStorage _children = new ShapeStorage();

        internal Group() : base(0, 0, 0, 0, Color.Empty) { }

        internal void DeleteSelectedChildren()
        {
            _children.DeleteSelected();
        }

        public int GetCount() { return _children.GetCount(); }
        public Shape GetChild(int index) { return _children.GetObject(index); }
        public void Add(Shape child) { _children.Add(child); }
        public override string GetName() { return "Group"; }

        internal override Rectangle GetBounds()
        {
            // Общая рамка должна вместить всех детей группы.
            Rectangle bounds = GetChild(0).GetBounds();
            for (int i = 1; i < GetCount(); i++)
            {
                bounds = Rectangle.Union(bounds, GetChild(i).GetBounds());
            }
            return bounds;
        }

        internal override void Translate(int dx, int dy)
        {
            for (int i = 0; i < GetCount(); i++)
            {
                GetChild(i).Translate(dx, dy);
            }
        }

        internal override bool CanResize(int dw, int dh, int maxWidth, int maxHeight)
        {
            for (int i = 0; i < GetCount(); i++)
            {
                if (!GetChild(i).CanResize(dw, dh, maxWidth, maxHeight))
                    return false;
            }
            return true;
        }

        internal override void ApplyResize(int dw, int dh)
        {
            for (int i = 0; i < GetCount(); i++)
            {
                GetChild(i).ApplyResize(dw, dh);
            }
        }

        public override void SetSelected(bool selected)
        {
            base.SetSelected(selected);
            for (int i = 0; i < GetCount(); i++)
            {
                GetChild(i).SetSelected(selected);
            }
        }

        public override void SetColor(Color color)
        {
            for (int i = 0; i < GetCount(); i++)
            {
                GetChild(i).SetColor(color);
            }
        }

        protected override void DrawShape(Graphics graphics)
        {
            for (int i = 0; i < GetCount(); i++)
            {
                GetChild(i).Draw(graphics);
            }
        }

        public override bool Contains(int px, int py)
        {
            for (int i = 0; i < GetCount(); i++)
            {
                if (GetChild(i).Contains(px, py))
                    return true;
            }
            return false;
        }

        internal override void Save(TextWriter writer, string indent)
        {
            writer.WriteLine(indent + GetName());
            _children.Save(writer, indent + "  ");
        }

        internal override void Load(TextReader reader, ShapeFactory factory)
        {
            _children = ShapeStorage.Load(reader, factory);
            if (GetCount() < 2)
                throw new FormatException("В группе должно быть не меньше двух объектов.");
        }
    }
}
