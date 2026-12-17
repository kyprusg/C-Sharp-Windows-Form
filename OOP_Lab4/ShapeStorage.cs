using System;
using System.Drawing;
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
