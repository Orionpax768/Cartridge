using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Cartridge
{
    public partial class AddCartridgeWindow : Window
    {
        private readonly CartridgeFacade _facade = new CartridgeFacade();

        public AddCartridgeWindow()
        {
            InitializeComponent();
            ModelComboBox.ItemsSource = _facade.GetModels();
            StatusComboBox.ItemsSource = _facade.GetStatuses();
            LocationComboBox.ItemsSource = _facade.GetLocations();

            if (ModelComboBox.Items.Count > 0) ModelComboBox.SelectedIndex = 0;
            if (StatusComboBox.Items.Count > 0) StatusComboBox.SelectedIndex = 0;
            if (LocationComboBox.Items.Count > 0) LocationComboBox.SelectedIndex = 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (ModelComboBox.SelectedItem is LookupItem model &&
                StatusComboBox.SelectedItem is LookupItem status &&
                LocationComboBox.SelectedItem is Location loc)
            {
                try
                {
                    _facade.AddCartridge(model.Id, status.Id, loc.Id, SerialTextBox.Text.Trim(), InventoryTextBox.Text.Trim());
                    DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения:\n" + ex.Message);
                }
            }
        }
    }
}