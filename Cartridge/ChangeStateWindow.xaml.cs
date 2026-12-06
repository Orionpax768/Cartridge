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
    public partial class ChangeStateWindow : Window
    {
        private readonly CartridgeFacade _facade = new CartridgeFacade();
        private readonly CartridgeItem _cartridge;

        public ChangeStateWindow(CartridgeItem cartridge)
        {
            InitializeComponent();
            _cartridge = cartridge;
            CartridgeInfoText.Text = $"{_cartridge.Manufacturer} {_cartridge.ModelTitle} ({_cartridge.Status})";

            StatusComboBox.ItemsSource = _facade.GetStatuses();
            LocationComboBox.ItemsSource = _facade.GetLocations();

            if (StatusComboBox.Items.Count > 0) StatusComboBox.SelectedIndex = 0;
            if (LocationComboBox.Items.Count > 0) LocationComboBox.SelectedIndex = 0;
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            if (StatusComboBox.SelectedItem is LookupItem status && LocationComboBox.SelectedItem is Location loc)
            {
                try
                {
                    _facade.UpdateState(_cartridge.Id, status.Id, loc.Id);
                    DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка обновления:\n" + ex.Message);
                }
            }
        }
    }
}