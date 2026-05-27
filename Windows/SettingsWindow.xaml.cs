using System.Windows;
using System.Windows.Controls;
using OOPLab6.Plugins;
using OOPLab6.Services;

namespace OOPLab6.Windows
{
    /// <summary>
    /// Window for selecting the active file processor and configuring its parameters.
    /// </summary>
    public partial class SettingsWindow : Window
    {
        private readonly FileService _fileService;
        private readonly Dictionary<string, Dictionary<string, object>> _storedSettings;

        public IFileProcessor? SelectedProcessor { get; private set; }
        public Dictionary<string, object>? SelectedParameters { get; private set; }

        public SettingsWindow(
            FileService fileService,
            IFileProcessor? currentProcessor,
            Dictionary<string, object> currentParameters)
        {
            InitializeComponent();
            _fileService = fileService;
            _storedSettings = new Dictionary<string, Dictionary<string, object>>();

            foreach (var proc in fileService.Processors)
            {
                ProcessorComboBox.Items.Add(proc);
                _storedSettings[proc.Name] = proc.GetDefaultParameters();
            }

            if (currentProcessor != null)
            {
                ProcessorComboBox.SelectedItem = currentProcessor;
                _storedSettings[currentProcessor.Name] = new Dictionary<string, object>(currentParameters);
            }
            else if (ProcessorComboBox.Items.Count > 0)
            {
                ProcessorComboBox.SelectedIndex = 0;
            }

            ProcessorComboBox.SelectionChanged += (_, _) => RefreshParameters();
            RefreshParameters();
        }

        private void RefreshParameters()
        {
            ParametersPanel.Children.Clear();
            if (ProcessorComboBox.SelectedItem is not IFileProcessor proc) return;

            if (!_storedSettings.TryGetValue(proc.Name, out var dict))
            {
                dict = proc.GetDefaultParameters();
                _storedSettings[proc.Name] = dict;
            }

            foreach (var kvp in dict)
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 4) };
                row.Children.Add(new TextBlock { Text = kvp.Key, Width = 140, VerticalAlignment = VerticalAlignment.Center });

                if (kvp.Value is int || kvp.Value is double)
                {
                    // Create the value label first so we can reference it in the slider handler
                    var valueLabel = new TextBlock
                    {
                        Text = ((int)Convert.ToDouble(kvp.Value)).ToString(),
                        Width = 30,
                        Margin = new Thickness(5, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    var slider = new Slider
                    {
                        Minimum = 0,
                        Maximum = 2,
                        Value = Convert.ToDouble(kvp.Value),
                        Width = 150,
                        IsSnapToTickEnabled = true,
                        TickFrequency = 1,
                        TickPlacement = System.Windows.Controls.Primitives.TickPlacement.BottomRight
                    };

                    slider.ValueChanged += (_, e) =>
                    {
                        int intValue = (int)e.NewValue;
                        _storedSettings[proc.Name][kvp.Key] = intValue;
                        valueLabel.Text = intValue.ToString();
                    };

                    row.Children.Add(slider);
                    row.Children.Add(valueLabel);
                }
                else
                {
                    var tb = new TextBox { Text = kvp.Value?.ToString(), Width = 180, Tag = kvp.Key };
                    tb.TextChanged += (_, _) => _storedSettings[proc.Name][kvp.Key] = tb.Text;
                    row.Children.Add(tb);
                }

                ParametersPanel.Children.Add(row);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProcessorComboBox.SelectedItem is IFileProcessor proc)
            {
                SelectedProcessor = proc;
                SelectedParameters = new Dictionary<string, object>(_storedSettings[proc.Name]);
                DialogResult = true;
                Close();
            }
        }
    }
}