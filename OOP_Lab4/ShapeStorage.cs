using System;
using System.IO;

namespace OOP_Lab4_VisualEditor
{
    internal class ShapeStorage : MyStorage<Shape>
    {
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
                Shape shape = factory.ReadShape(reader);
                storage.Add(shape);
            }
            return storage;
        }
    }
}
