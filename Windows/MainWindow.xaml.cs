using OOPLab6.Factories;
using OOPLab6.Plugins;
using OOPLab6.Renderers;
using OOPLab6.Services;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Linq;

using OOPLab6.Commands;
using OOPLab6.Observers;

namespace OOPLab6
{
    public partial class MainWindow : Window, IFiguraListObserver
    {
        private readonly FactoryRegistry _fabrikaRegistry = new();
        private readonly RendererRegistry _rendererRegistry = new();

        private readonly SpisokFigur _spisok = new();

        private IFiguraFactory? _aktivnaiaFabrika;
        private Point _startPoint;
        private bool _isDrawing;
        private UIElement? _previewElement;

        private Brush _tsvetKontura = Brushes.Black;
        private Brush _tsvetZalivki = Brushes.Transparent;
        private double _tolshchina = 2.0;

        private static readonly (string Name, Brush Brush)[] _palette =
        [
            ("Чёрный", Brushes.Black),
            ("Белый", Brushes.White),
            ("Красный", Brushes.Crimson),
            ("Синий", Brushes.SteelBlue),
            ("Зелёный", Brushes.ForestGreen),
            ("Оранжевый", Brushes.DarkOrange),
            ("Фиолетовый", Brushes.MediumPurple),
            ("Прозрачный", Brushes.Transparent),
        ];

        private ToggleButton? _activeShapeButton;
        private Border? _activeStrokeSwatch;
        private Border? _activeFillSwatch;

        private readonly FileService _fileService;
        private IFileProcessor? _activeProcessor;
        private Dictionary<string, object> _activeParameters = new();

        private readonly CommandHistory _commandHistory = new();

        public MainWindow()
        {
            InitializeComponent();

            _spisok.Subscribe(this);

            var pluginLoader = new PluginLoader();
            var pluginsPath = System.IO.Path.Combine(
                System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppDomain.CurrentDomain.BaseDirectory, "plugins");

            var loadedPlugins = new List<IPlugin>();

            foreach (var plugin in PluginLoader.LoadFromDirectory(pluginsPath))
            {
                loadedPlugins.Add(plugin);

                foreach (var factory in plugin.Factories)
                    _fabrikaRegistry.Register(factory);

                foreach (var (figType, renderer) in plugin.Renderers)
                    _rendererRegistry.Register(figType, renderer);
            }

            var allProcessors = loadedPlugins.SelectMany(p => p.FileProcessors).ToList();
            _fileService = new FileService(allProcessors);
            _activeProcessor = allProcessors.FirstOrDefault();
            _activeParameters = _activeProcessor?.GetDefaultParameters() ?? new Dictionary<string, object>();

            foreach (var factory in _fabrikaRegistry.Factories)
            {
                var btn = new ToggleButton
                {
                    Content = $"{factory.Ikona} {factory.Nazvanie}",
                    Padding = new Thickness(6, 3, 6, 3),
                    Margin = new Thickness(2, 0, 2, 0),
                    Tag = factory,
                    ToolTip = $"Нарисовать: {factory.Nazvanie}"
                };
                btn.Click += ShapeButton_Click;
                ShapeToolBar.Items.Insert(ShapeToolBar.Items.Count - 10, btn);
            }

            foreach (var (name, brush) in _palette)
            {
                var swatch = MakeSwatch(brush, name);
                swatch.MouseLeftButtonDown += (_, _) =>
                {
                    _tsvetKontura = brush;
                    HighlightSwatch(ref _activeStrokeSwatch, swatch, "#333333");
                };
                StrokeColorPanel.Items.Add(swatch);
                if (brush == Brushes.Black) HighlightSwatch(ref _activeStrokeSwatch, swatch, "#333333");
            }

            foreach (var (name, brush) in _palette)
            {
                var swatch = MakeSwatch(brush, name);
                swatch.MouseLeftButtonDown += (_, _) =>
                {
                    _tsvetZalivki = brush;
                    HighlightSwatch(ref _activeFillSwatch, swatch, "#777777");
                };
                FillColorPanel.Items.Add(swatch);
                if (brush == Brushes.Transparent) HighlightSwatch(ref _activeFillSwatch, swatch, "#777777");
            }

            ThicknessSlider.ValueChanged += (_, e) =>
            {
                _tolshchina = e.NewValue;
                ThicknessLabel.Text = e.NewValue.ToString("F0");
            };

            KeyDown += (_, e) =>
            {
                if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control)
                    Undo();
            };

            if (ShapeToolBar.Items.OfType<ToggleButton>().FirstOrDefault() is { } first)
                first.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

        /// <summary>
        /// Observer callback: automatically redraws canvas and updates UI whenever figure list changes.
        /// </summary>
        public void OnFiguraListChanged(SpisokFigur sender)
        {
            Redraw();
            UpdateUI();
        }

        private void MenuSave_Click(object sender, RoutedEventArgs e)
        {
            if (_activeProcessor == null) { MessageBox.Show("No file processor available."); return; }
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Filter = $"{_activeProcessor.Name}|*{_activeProcessor.FileExtension}|All files|*.*",
                DefaultExt = _activeProcessor.FileExtension.TrimStart('.')
            };
            if (dlg.ShowDialog() != true) return;

            _fileService.Save(dlg.FileName, _spisok.Figury, _activeProcessor, _activeParameters);
            StatusText.Text = $"Saved: {dlg.FileName}";
        }

        private void MenuLoad_Click(object sender, RoutedEventArgs e)
        {
            if (_activeProcessor == null) return;
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = $"{_activeProcessor.Name}|*{_activeProcessor.FileExtension}|All files|*.*"
            };
            if (dlg.ShowDialog() != true) return;

            var loaded = _fileService.Load(dlg.FileName, _activeProcessor, _activeParameters);
            _spisok.Ochistit();               // triggers Notify → OnFiguraListChanged
            foreach (var f in loaded)
                _spisok.Dobavit(f);           // each triggers Notify
            StatusText.Text = $"Loaded: {dlg.FileName}";
        }

        private void MenuSettings_Click(object sender, RoutedEventArgs e)
        {
            var win = new Windows.SettingsWindow(_fileService, _activeProcessor, _activeParameters);
            if (win.ShowDialog() == true)
            {
                _activeProcessor = win.SelectedProcessor;
                _activeParameters = win.SelectedParameters ?? new Dictionary<string, object>();
                StatusText.Text = $"Processor: {_activeProcessor?.Name}";
            }
        }

        private void ShapeButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not ToggleButton clicked) return;

            foreach (var btn in ShapeToolBar.Items.OfType<ToggleButton>())
                btn.IsChecked = (btn == clicked);

            _aktivnaiaFabrika = clicked.Tag as IFiguraFactory;
            _activeShapeButton = clicked;

            StatusText.Text = $"Инструмент: {_aktivnaiaFabrika?.Nazvanie}";
            DrawingCanvas.Cursor = Cursors.Cross;
        }

        private void UndoButton_Click(object sender, RoutedEventArgs e) => Undo();
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            _commandHistory.Execute(new ClearCanvasCommand(_spisok));
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            if (_aktivnaiaFabrika == null) return;

            _startPoint = e.GetPosition(DrawingCanvas);
            _isDrawing = true;
            DrawingCanvas.CaptureMouse();
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            var pos = e.GetPosition(DrawingCanvas);
            CoordsText.Text = $"x={pos.X:F0}  y={pos.Y:F0}";

            if (!_isDrawing || _aktivnaiaFabrika == null) return;

            RemovePreview();

            var preview = _aktivnaiaFabrika.Sozdat(
                _startPoint, pos,
                _tsvetKontura, _tsvetZalivki, _tolshchina);

            var renderer = _rendererRegistry.GetRenderer(preview);
            if (renderer == null) return;

            _previewElement = renderer.Render(preview, isPreview: true);
            DrawingCanvas.Children.Add(_previewElement);
        }

        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDrawing || _aktivnaiaFabrika == null) return;

            _isDrawing = false;
            DrawingCanvas.ReleaseMouseCapture();

            var endPoint = e.GetPosition(DrawingCanvas);
            RemovePreview();

            var figura = _aktivnaiaFabrika.Sozdat(
                _startPoint, endPoint,
                _tsvetKontura, _tsvetZalivki, _tolshchina);

            // Command pattern: encapsulate the add operation for undo support
            _commandHistory.Execute(new AddFiguraCommand(_spisok, figura));
        }

        private void Canvas_MouseLeave(object sender, MouseEventArgs e)
        {
            if (_isDrawing)
            {
                _isDrawing = false;
                DrawingCanvas.ReleaseMouseCapture();
                RemovePreview();
            }
            CoordsText.Text = "";
        }

        private void Redraw() => _rendererRegistry.RenderAll(_spisok.Figury, DrawingCanvas);

        private void RemovePreview()
        {
            if (_previewElement != null)
            {
                DrawingCanvas.Children.Remove(_previewElement);
                _previewElement = null;
            }
        }

        private void Undo()
        {
            _commandHistory.Undo();
            // Redraw and UpdateUI are triggered automatically by SpisokFigur.Notify()
        }

        private void UpdateUI()
        {
            CountText.Text = $"Фигур: {_spisok.Kolichestvo}";

            ShapeListBox.Items.Clear();
            foreach (var f in _spisok.Figury)
                ShapeListBox.Items.Add(f.Opisanie());

            if (ShapeListBox.Items.Count > 0)
                ShapeListBox.ScrollIntoView(ShapeListBox.Items[^1]);
        }

        private static Border MakeSwatch(Brush brush, string tooltip)
        {
            var isTransparent = brush == Brushes.Transparent;

            var swatch = new Border
            {
                Width = 20,
                Height = 20,
                Background = isTransparent ? Brushes.White : brush,
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(1),
                ToolTip = tooltip,
                Cursor = Cursors.Hand
            };

            if (isTransparent)
            {
                var line = new Line
                {
                    X1 = 0,
                    Y1 = 20,
                    X2 = 20,
                    Y2 = 0,
                    Stroke = Brushes.Red,
                    StrokeThickness = 1.5
                };
                swatch.Child = new Canvas { Children = { line } };
            }

            return swatch;
        }

        private static void HighlightSwatch(ref Border? current, Border next, string colorHex)
        {
            if (current != null)
            {
                current.BorderBrush = Brushes.Gray;
                current.BorderThickness = new Thickness(1);
            }
            next.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHex));
            next.BorderThickness = new Thickness(2);
            current = next;
        }
    }
}