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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Cartridge
{
    public partial class MainWindow : Window
    {
        private readonly CartridgeFacade _facade = new CartridgeFacade();

        public MainWindow()
        {
            InitializeComponent();
            LoadPrinters();
        }

        private void LoadPrinters()
        {
            try
            {
                var printers = _facade.GetPrinters();
                PrintersComboBox.ItemsSource = printers;
                if (printers.Count > 0) PrintersComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadCartridges()
        {
            if (PrintersComboBox.SelectedItem is LookupItem printer)
            {
                var items = _facade.GetCartridgesByPrinter(printer.Id);
                CartridgesGrid.ItemsSource = items;
                StatsTextBlock.Text = _facade.GetSummary(items);
            }
        }

        private void PrintersComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadCartridges();
        private void RefreshButton_Click(object sender, RoutedEventArgs e) => LoadCartridges();

        private void AddCartridge_Click(object sender, RoutedEventArgs e)
        {
            if (new AddCartridgeWindow().ShowDialog() == true) LoadCartridges();
        }

        private void IssueCartridge_Click(object sender, RoutedEventArgs e)
        {
            if (CartridgesGrid.SelectedItem is CartridgeItem item)
            {
                if (new IssueCartridgeWindow(item).ShowDialog() == true) LoadCartridges();
            }
            else MessageBox.Show("Выберите картридж из таблицы!");
        }

        private void ChangeState_Click(object sender, RoutedEventArgs e)
        {
            if (CartridgesGrid.SelectedItem is CartridgeItem item)
            {
                if (new ChangeStateWindow(item).ShowDialog() == true) LoadCartridges();
            }
            else MessageBox.Show("Выберите картридж из таблицы!");
        }
    }
}