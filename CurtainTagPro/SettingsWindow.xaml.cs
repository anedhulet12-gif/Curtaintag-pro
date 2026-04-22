using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace CurtainTagPro
{
    public partial class SettingsWindow : Window
    {
        private AppConfig _config;

        public ObservableCollection<MapEntry> STCMapConfig { get; set; }
        public ObservableCollection<MapEntry> CondMapConfig { get; set; }

        public SettingsWindow(List<string> dimTypes)
        {
            InitializeComponent();

            // Load settings
            _config = ConfigManager.Load();

            // Populate Dimensions dropdown
            cmbDimTypes.ItemsSource = dimTypes;
            if (dimTypes.Contains(_config.SelectedDimensionTypeName))
            {
                cmbDimTypes.SelectedItem = _config.SelectedDimensionTypeName;
            }
            else if (dimTypes.Count > 0)
            {
                cmbDimTypes.SelectedIndex = 0;
            }

            txtSpacing.Text = _config.DimensionRowGapMM.ToString();

            // Populate Grids
            STCMapConfig = new ObservableCollection<MapEntry>(_config.STCMap);
            CondMapConfig = new ObservableCollection<MapEntry>(_config.ConditionMap);

            dgSTC.ItemsSource = STCMapConfig;
            dgCondition.ItemsSource = CondMapConfig;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtSpacing.Text, out double newSpacing) && newSpacing > 0)
            {
                _config.DimensionRowGapMM = newSpacing;
                _config.SelectedDimensionTypeName = cmbDimTypes.SelectedItem?.ToString() ?? "";
                
                // Keep only valid entries
                _config.STCMap = STCMapConfig.Where(x => !string.IsNullOrWhiteSpace(x.Key) && !string.IsNullOrWhiteSpace(x.Value)).ToList();
                _config.ConditionMap = CondMapConfig.Where(x => !string.IsNullOrWhiteSpace(x.Key) && !string.IsNullOrWhiteSpace(x.Value)).ToList();

                ConfigManager.Save(_config);

                MessageBox.Show("Settings saved successfully!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid spacing value. Please enter a valid number.");
            }
        }
    }
}
