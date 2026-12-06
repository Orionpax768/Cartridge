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
    /// <summary>
    /// Логика взаимодействия для IssueCartridgeWindow.xaml
    /// </summary>
    public partial class IssueCartridgeWindow : Window
    {
        private readonly CartridgeFacade _facade = new CartridgeFacade();
        private readonly CartridgeItem _cartridge;

        public IssueCartridgeWindow(CartridgeItem cartridge)
        {
            InitializeComponent();
            _cartridge = cartridge;
            CartridgeInfoText.Text = $"Картридж: {_cartridge.Manufacturer} {_cartridge.ModelTitle} (Инв. №{_cartridge.InventoryNumber})";
        }

        private void Issue_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(FioTextBox.Text) || String.IsNullOrWhiteSpace(CabinetTextBox.Text) || String.IsNullOrWhiteSpace(BoxTextBox.Text))
            {
                MessageBox.Show("Заполните ФИО, кабинет и коробку!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _facade.IssueCartridge(_cartridge.Id, FioTextBox.Text.Trim(), CabinetTextBox.Text.Trim(), BoxTextBox.Text.Trim());
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выдаче:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}