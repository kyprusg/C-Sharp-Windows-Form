using System.Drawing;
using System.Windows.Forms;

namespace OOP_Lab4_VisualEditor
{
    internal class ShapeTree : TreeView
    {
        private ShapeStorage _storage;

        internal void Bind(ShapeStorage storage)
        {
            if (_storage != null)
                _storage.Changed -= Rebuild;

            _storage = storage;
            _storage.Changed += Rebuild;
            Rebuild();
        }

        private void Rebuild()
        {
            BeginUpdate();
            Nodes.Clear();
            for (int i = 0; i < _storage.GetCount(); i++)
                AddNode(Nodes, _storage.GetObject(i));

            ExpandAll();
            SelectedNode = null;
            EndUpdate();
        }

        private void AddNode(TreeNodeCollection parent, Shape shape)
        {
            TreeNode node = parent.Add((parent.Count + 1) + ". " + shape.GetName());
            node.Tag = shape;
            if (shape.GetSelected())
            {
                node.BackColor = Color.LightCoral;
                node.ForeColor = Color.Black;
            }

            Group group = shape as Group;
            if (group != null)
                for (int i = 0; i < group.GetCount(); i++)
                    AddNode(node.Nodes, group.GetChild(i));
        }
    }
}
