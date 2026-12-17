using OOP_Lab4_VisualEditor;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace OOP_Lab4
{
    public partial class Form1 : Form
    {
        private ShapeStorage _shapes = new ShapeStorage();
        private ShapeFactory _factory = new EditorShapeFactory();
        private const int MIN_WIDTH = 600;
        private const int MIN_HEIGHT = 450;
        private ToolStripButton _colorButton;

        private ShapeType _currentShapeType = ShapeType.Circle;
        private Color _currentColor = Color.CornflowerBlue;

        private const int MOVE_STEP = 6;
        private const int RESIZE_STEP = 6;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Л.Р. 6 — Группировка и сохранение";
            this.MinimumSize = new Size(MIN_WIDTH, MIN_HEIGHT);
            this.KeyPreview = true;

            SetupMenusAndToolbar();
            SetupCanvasEvents();
        }

        private void SetupMenusAndToolbar()
        {
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");
            AddMenuAction(fileMenu, "Открыть...", Keys.Control | Keys.O, OnOpenProjectClick);
            AddMenuAction(fileMenu, "Сохранить как...", Keys.Control | Keys.S, OnSaveProjectClick);
            menuStrip1.Items.Add(fileMenu);
            MainMenuStrip = menuStrip1;

            ToolStripMenuItem shapesMenu = new ToolStripMenuItem("Фигуры");
            AddShapeOption(shapesMenu, "Круг", ShapeType.Circle);
            AddShapeOption(shapesMenu, "Квадрат", ShapeType.Square);
            AddShapeOption(shapesMenu, "Эллипс", ShapeType.Ellipse);
            AddShapeOption(shapesMenu, "Прямоугольник", ShapeType.Rectangle);
            AddShapeOption(shapesMenu, "Треугольник", ShapeType.Triangle);
            AddShapeOption(shapesMenu, "Отрезок", ShapeType.Line);

            ToolStripMenuItem actionsMenu = new ToolStripMenuItem("Действия");
            actionsMenu.DropDownItems.Add("Выбрать цвет...", null, OnChooseColorClick);
            actionsMenu.DropDownItems.Add("Выделить все (Ctrl+A)", null, OnSelectAllClick);
            actionsMenu.DropDownItems.Add("Удалить выбранные (Del)", null, OnDeleteClick);
            AddMenuAction(actionsMenu, "Сгруппировать", Keys.Control | Keys.G, OnGroupSelectedClick);
            AddMenuAction(actionsMenu, "Разгруппировать", Keys.Control | Keys.Shift | Keys.G, OnUngroupSelectedClick);
            actionsMenu.DropDownItems.Add("Очистить всё", null, OnClearAllClick);

            menuStrip1.Items.Add(shapesMenu);
            menuStrip1.Items.Add(actionsMenu);

            _colorButton = new ToolStripButton("Цвет");
            _colorButton.BackColor = _currentColor;
            _colorButton.Click += OnChooseColorClick;
            toolStrip1.Items.Add(_colorButton);

            ToolStripButton btnDelete = new ToolStripButton("Удалить (Del)");
            btnDelete.Click += OnDeleteClick;
            toolStrip1.Items.Add(btnDelete);

            UpdateToolbarSelection();
        }

        private void OnOpenProjectClick(object sender, EventArgs e)
        {
            OpenProject();
        }

        private void OnSaveProjectClick(object sender, EventArgs e)
        {
            SaveProject();
        }

        private void OnGroupSelectedClick(object sender, EventArgs e)
        {
            GroupSelected();
        }

        private void OnUngroupSelectedClick(object sender, EventArgs e)
        {
            UngroupSelected();
        }

        private void AddMenuAction(ToolStripMenuItem menu, string title,
                                          Keys shortcut, EventHandler handler)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(title);
            item.ShortcutKeys = shortcut;
            item.Click += handler;
            menu.DropDownItems.Add(item);
        }

        private void AddShapeOption(ToolStripMenuItem parentMenu, string title, ShapeType type)
        {
            ToolStripMenuItem menuItem = new ToolStripMenuItem(title);
            menuItem.Tag = type;
            menuItem.Click += OnShapeToolClick;
            parentMenu.DropDownItems.Add(menuItem);

            ToolStripButton toolBtn = new ToolStripButton(title);
            toolBtn.Tag = type;
            toolBtn.Click += OnShapeToolClick;
            toolStrip1.Items.Add(toolBtn);
        }

        private void OnShapeToolClick(object sender, EventArgs e)
        {
            ToolStripItem clickedItem = (ToolStripItem)sender;
            _currentShapeType = (ShapeType)clickedItem.Tag;
            UpdateToolbarSelection();
        }

        private void OnChooseColorClick(object sender, EventArgs e)
        {
            ChooseColor();
        }

        private void OnSelectAllClick(object sender, EventArgs e)
        {
            SelectAllShapes();
        }

        private void OnDeleteClick(object sender, EventArgs e)
        {
            DeleteSelectedShapes();
        }

        private void OnClearAllClick(object sender, EventArgs e)
        {
            ClearAllShapes();
        }

        private void UpdateToolbarSelection()
        {
            for (int i = 0; i < toolStrip1.Items.Count; i++)
            {
                ToolStripButton btn = toolStrip1.Items[i] as ToolStripButton;
                if (btn != null && btn.Tag != null)
                {
                    ShapeType type = (ShapeType)btn.Tag;
                    btn.Checked = (type == _currentShapeType);
                }
            }
        }

        private void SetupCanvasEvents()
        {
            pictureBox1.Paint += PictureBox1_Paint;
            pictureBox1.MouseDown += PictureBox1_MouseDown;
            pictureBox1.Resize += PictureBox1_Resize;
        }

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                _shapes.GetObject(i).Draw(e.Graphics);
            }
        }

        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            bool isCtrlPressed = (ModifierKeys & Keys.Control) == Keys.Control;
            Shape clickedShape = null;

            for (int i = _shapes.GetCount() - 1; i >= 0; i--)
            {
                if (_shapes.GetObject(i).Contains(e.X, e.Y))
                {
                    clickedShape = _shapes.GetObject(i);
                    break;
                }
            }

            if (clickedShape != null)
            {
                if (isCtrlPressed)
                {
                    clickedShape.SetSelected(!clickedShape.GetSelected());
                }
                else
                {
                    DeselectAll();
                    clickedShape.SetSelected(true);
                }
            }
            else
            {
                if (!isCtrlPressed)
                {
                    DeselectAll();
                }

                Shape newShape = CreateShape(e.X, e.Y);
                newShape.SetSelected(true);
                _shapes.Add(newShape);
            }

            pictureBox1.Invalidate();
        }

        private Shape CreateShape(int x, int y)
        {
            Shape shape = _factory.CreateShape(_currentShapeType.ToString(), x, y, _currentColor);
            shape.ClampToBounds(pictureBox1.ClientSize.Width, pictureBox1.ClientSize.Height);
            return shape;
        }

        private void PictureBox1_Resize(object sender, EventArgs e)
        {
            ClampShapesToCanvas();
        }

        private void ClampShapesToCanvas()
        {
            int w = pictureBox1.ClientSize.Width;
            int h = pictureBox1.ClientSize.Height;

            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                _shapes.GetObject(i).ClampToBounds(w, h);
            }
            pictureBox1.Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            int maxW = pictureBox1.ClientSize.Width;
            int maxH = pictureBox1.ClientSize.Height;
            bool handled = false;

            switch (keyData)
            {
                case Keys.Left:
                    MoveSelected(-MOVE_STEP, 0, maxW, maxH);
                    handled = true;
                    break;
                case Keys.Right:
                    MoveSelected(MOVE_STEP, 0, maxW, maxH);
                    handled = true;
                    break;
                case Keys.Up:
                    MoveSelected(0, -MOVE_STEP, maxW, maxH);
                    handled = true;
                    break;
                case Keys.Down:
                    MoveSelected(0, MOVE_STEP, maxW, maxH);
                    handled = true;
                    break;

                case Keys.Shift | Keys.Right:
                    ResizeSelected(RESIZE_STEP, 0, maxW, maxH);
                    handled = true;
                    break;
                case Keys.Shift | Keys.Left:
                    ResizeSelected(-RESIZE_STEP, 0, maxW, maxH);
                    handled = true;
                    break;
                case Keys.Shift | Keys.Down:
                    ResizeSelected(0, RESIZE_STEP, maxW, maxH);
                    handled = true;
                    break;
                case Keys.Shift | Keys.Up:
                    ResizeSelected(0, -RESIZE_STEP, maxW, maxH);
                    handled = true;
                    break;
                case Keys.Add:
                case Keys.Oemplus:
                case Keys.Shift | Keys.Oemplus:
                    ResizeSelected(RESIZE_STEP, RESIZE_STEP, maxW, maxH);
                    handled = true;
                    break;
                case Keys.Subtract:
                case Keys.OemMinus:
                case Keys.Shift | Keys.OemMinus:
                    ResizeSelected(-RESIZE_STEP, -RESIZE_STEP, maxW, maxH);
                    handled = true;
                    break;

                case Keys.Delete:
                case Keys.Back:
                    DeleteSelectedShapes();
                    handled = true;
                    break;
                case Keys.Control | Keys.A:
                    SelectAllShapes();
                    handled = true;
                    break;
                case Keys.Escape:
                    DeselectAll();
                    pictureBox1.Invalidate();
                    handled = true;
                    break;
            }

            if (handled) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void MoveSelected(int dx, int dy, int maxW, int maxH)
        {
            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                Shape shape = _shapes.GetObject(i);
                if (shape.GetSelected())
                {
                    shape.Move(dx, dy, maxW, maxH);
                }
            }
            pictureBox1.Invalidate();
        }

        private void ResizeSelected(int dw, int dh, int maxW, int maxH)
        {
            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                Shape shape = _shapes.GetObject(i);
                if (shape.GetSelected())
                {
                    shape.Resize(dw, dh, maxW, maxH);
                }
            }
            UpdateCanvasMinimum();
            pictureBox1.Invalidate();
        }

        private void DeleteSelectedShapes()
        {
            for (int i = _shapes.GetCount() - 1; i >= 0; i--)
            {
                if (_shapes.GetObject(i).GetSelected())
                {
                    _shapes.RemoveAt(i);
                }
            }
            UpdateCanvasMinimum();
            pictureBox1.Invalidate();
        }

        private void ClearAllShapes()
        {
            _shapes = new ShapeStorage();
            UpdateCanvasMinimum();
            pictureBox1.Invalidate();
        }

        private void ChooseColor()
        {
            colorDialog1.Color = _currentColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                _currentColor = colorDialog1.Color;
                _colorButton.BackColor = _currentColor;

                for (int i = 0; i < _shapes.GetCount(); i++)
                {
                    Shape shape = _shapes.GetObject(i);
                    if (shape.GetSelected())
                    {
                        shape.SetColor(_currentColor);
                    }
                }
                pictureBox1.Invalidate();
            }
        }

        private void SelectAllShapes()
        {
            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                _shapes.GetObject(i).SetSelected(true);
            }
            pictureBox1.Invalidate();
        }

        private void DeselectAll()
        {
            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                _shapes.GetObject(i).SetSelected(false);
            }
        }

        private void GroupSelected()
        {
            Group group = new Group();
            int lastSelected = -1;
            //собирает выделенные объекты в группу
            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                Shape shape = _shapes.GetObject(i);
                if (shape.GetSelected())
                {
                    group.Add(shape);
                    lastSelected = i;
                }
            }

            if (group.GetCount() < 2)
                return;

            //формирует новое содержимое рабочего поля
            ShapeStorage result = new ShapeStorage();
            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                Shape shape = _shapes.GetObject(i);
                if (!shape.GetSelected())
                    result.Add(shape);
                if (i == lastSelected)
                    result.Add(group);
            }
            group.SetSelected(true);
            _shapes = result;
            UpdateCanvasMinimum();
            pictureBox1.Invalidate();
        }

        private void UngroupSelected()
        {
            ShapeStorage result = new ShapeStorage();
            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                Shape shape = _shapes.GetObject(i);
                Group group = shape as Group;
                if (group == null || !group.GetSelected())
                {
                    result.Add(shape);
                    continue;
                }

                // Один вызов снимает только внешний уровень; вложенные группы остаются группами.
                for (int j = 0; j < group.GetCount(); j++)
                    result.Add(group.GetChild(j));
            }
            _shapes = result;
            UpdateCanvasMinimum();
            pictureBox1.Invalidate();
        }

        private void UpdateCanvasMinimum()
        {
            // Окно не должно сжимать рисунок сильнее, чем допускает размер крупнейшего объекта.
            int minWidth = MIN_WIDTH;
            int minHeight = MIN_HEIGHT;
            int frameWidth = Width - pictureBox1.ClientSize.Width;
            int frameHeight = Height - pictureBox1.ClientSize.Height;
            for (int i = 0; i < _shapes.GetCount(); i++)
            {
                Rectangle bounds = _shapes.GetObject(i).GetBounds();
                minWidth = Math.Max(minWidth, bounds.Width + frameWidth);
                minHeight = Math.Max(minHeight, bounds.Height + frameHeight);
            }
            MinimumSize = new Size(minWidth, minHeight);
        }

        private void SaveProject()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Текстовый рисунок (*.txt)|*.txt";
                dialog.DefaultExt = "txt";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    using (StreamWriter writer = new StreamWriter(dialog.FileName, false, Encoding.UTF8))
                        _shapes.Save(writer);
                }
                catch (Exception ex)
                {
                    ShowFileError("Не удалось сохранить рисунок.", ex);
                }
            }
        }

        private void OpenProject()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Текстовый рисунок (*.txt)|*.txt";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                ShapeStorage loaded;
                try
                {
                    using (StreamReader reader = new StreamReader(dialog.FileName, Encoding.UTF8))
                    {
                        loaded = ShapeStorage.Load(reader, _factory);
                        if (!string.IsNullOrWhiteSpace(reader.ReadToEnd()))
                            throw new FormatException("В конце файла найдены лишние данные.");
                    }
                }
                catch (Exception ex)
                {
                    ShowFileError("Не удалось открыть рисунок.", ex);
                    return;
                }

                // Сначала расширяем поле, если это нужно для сохранённых координат.
                FitLoadedCanvas(loaded);
                // Подменяем текущий контейнер только после успешного чтения файла.
                _shapes = loaded;
                UpdateCanvasMinimum();
                ClampShapesToCanvas();
            }
        }

        private void FitLoadedCanvas(ShapeStorage loaded)
        {
            long width = Width;
            long height = Height;
            int frameWidth = Width - pictureBox1.ClientSize.Width;
            int frameHeight = Height - pictureBox1.ClientSize.Height;
            for (int i = 0; i < loaded.GetCount(); i++)
            {
                Rectangle bounds = loaded.GetObject(i).GetBounds();
                width = Math.Max(width, (long)bounds.Right + frameWidth);
                height = Math.Max(height, (long)bounds.Bottom + frameHeight);
            }

            Size screenSize = Screen.FromControl(this).WorkingArea.Size;
            int newWidth = Math.Max(Width, (int)Math.Min(width, screenSize.Width));
            int newHeight = Math.Max(Height, (int)Math.Min(height, screenSize.Height));
            Size = new Size(newWidth, newHeight);
        }

        private void ShowFileError(string message, Exception error)
        {
            MessageBox.Show(this, message + Environment.NewLine + error.Message,
                            "Рисунок", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
