using System.Collections.Generic;
using System;
using System.Drawing;
using System.IO;

namespace OOP_Lab4_VisualEditor
{
    internal class ShapeStorage : MyStorage<Shape>
    {
        // Один и тот же порядок при записи и чтении концов стрелок.
        internal List<Shape> AllObjects()
        {
            List<Shape> result = new List<Shape>();
            for (int i = 0; i < GetCount(); i++)
                AddBranch(GetObject(i), result);
            return result;
        }

        private void AddBranch(Shape shape, List<Shape> result)
        {
            result.Add(shape);
            Group group = shape as Group;
            if (group != null)
                for (int i = 0; i < group.GetCount(); i++)
                    AddBranch(group.GetChild(i), result);
        }

        internal List<Shape> SelectedObjects()
        {
            List<Shape> selected = new List<Shape>();
            for (int i = 0; i < GetCount(); i++)
                FindSelected(GetObject(i), selected);
            return selected;
        }

        private void FindSelected(Shape shape, List<Shape> selected)
        {
            if (shape.GetSelected())
            {
                selected.Add(shape);
                return;
            }
            Group group = shape as Group;
            if (group != null)
                for (int i = 0; i < group.GetCount(); i++)
                    FindSelected(group.GetChild(i), selected);
        }

        internal void DeleteSelected()
        {
            for (int i = GetCount() - 1; i >= 0; i--)
            {
                Shape shape = GetObject(i);
                if (shape.GetSelected())
                {
                    RemoveAt(i);
                    continue;
                }

                Group group = shape as Group;
                if (group == null) continue;
                group.DeleteSelectedChildren();
                if (group.GetCount() == 0) RemoveAt(i);
                else if (group.GetCount() == 1) SetObject(i, group.GetChild(0));
            }
        }

        internal void Save(TextWriter writer, string indent = "")
        {
            writer.WriteLine(indent + GetCount());
            for (int i = 0; i < GetCount(); i++)
            {
                Shape shape = GetObject(i);
                shape.Save(writer, indent);
            }
        }

        internal static ShapeStorage Load(TextReader reader, ShapeFactory factory)
        {
            string line = reader.ReadLine();
            if (line == null)
            {
                throw new FormatException("В файле отсутствует количество объектов.");
            }

            int count = int.Parse(line);
            if (count < 0)
            {
                throw new FormatException("Количество объектов не может быть отрицательным.");
            }

            ShapeStorage storage = new ShapeStorage();
            for (int i = 0; i < count; i++)
            {
                string tag = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(tag))
                {
                    throw new FormatException("Отсутствует тип фигуры.");
                }

                // Фабрика создаёт объект, а сам объект читает свои данные.
                tag = tag.Trim();
                Shape shape = factory.CreateShape(tag, 0, 0, Color.Empty);
                shape.Load(reader, factory);
                storage.Add(shape);
            }
            return storage;
        }
    }
}

