using CoffeeShop.Models;
using CoffeeShop.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeShop.Views
{
    public partial class InventoryPage : Page
    {
        private readonly InventoryViewModel _vm;
        private Inventory? _editing;

        public InventoryPage()
        {
            InitializeComponent();
            _vm = new InventoryViewModel();
            _ = LoadAsync();
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            await _vm.LoadAsync();
            GridInventory.ItemsSource = _vm.Items;

            if (_vm.LowStockItems.Count > 0)
            {
                LowStockBanner.Visibility = Visibility.Visible;
                TxtLowStockMsg.Text = $"{_vm.LowStockItems.Count} item(s) are running low on stock and need restocking.";
            }
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridInventory.SelectedItem is Inventory inv) PopulateForm(inv);
        }

        private void PopulateForm(Inventory inv)
        {
            _editing         = inv;
            TxtFormTitle.Text = "Edit Item";
            TxtName.Text     = inv.ItemName;
            TxtCategory.Text = inv.Category ?? "";
            TxtUnit.Text     = inv.Unit ?? "";
            TxtStock.Text    = inv.CurrentStock.ToString("F2");
            TxtMinStock.Text = inv.MinStockLevel.ToString("F2");
            TxtMaxStock.Text = inv.MaxStockLevel?.ToString("F2") ?? "";
            TxtCost.Text     = inv.CostPerUnit?.ToString("F2") ?? "";
            TxtSupplier.Text = inv.Supplier ?? "";
        }

        private void AddNew_Click(object sender, RoutedEventArgs e)
        {
            _editing = new Inventory();
            TxtFormTitle.Text = "New Inventory Item";
            TxtName.Text = TxtCategory.Text = TxtUnit.Text = TxtStock.Text =
            TxtMinStock.Text = TxtMaxStock.Text = TxtCost.Text = TxtSupplier.Text = "";
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null) { MessageBox.Show("Select or create an item first."); return; }
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            { MessageBox.Show("Item name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            _editing.ItemName    = TxtName.Text.Trim();
            _editing.Category    = TxtCategory.Text.Trim();
            _editing.Unit        = TxtUnit.Text.Trim();
            _editing.Supplier    = TxtSupplier.Text.Trim();

            if (decimal.TryParse(TxtStock.Text,    out var stock))    _editing.CurrentStock  = stock;
            if (decimal.TryParse(TxtMinStock.Text, out var minStock)) _editing.MinStockLevel = minStock;
            if (decimal.TryParse(TxtMaxStock.Text, out var maxStock)) _editing.MaxStockLevel = maxStock;
            if (decimal.TryParse(TxtCost.Text,     out var cost))     _editing.CostPerUnit   = cost;

            _editing.LastRestocked = System.DateTime.Now;

            await _vm.SaveAsync(_editing);
            GridInventory.ItemsSource = null;
            GridInventory.ItemsSource = _vm.Items;

            if (_vm.LowStockItems.Count > 0)
            {
                LowStockBanner.Visibility = Visibility.Visible;
                TxtLowStockMsg.Text = $"{_vm.LowStockItems.Count} item(s) are running low on stock.";
            }
            else LowStockBanner.Visibility = Visibility.Collapsed;

            MessageBox.Show("Inventory saved.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null || _editing.InventoryID == 0) return;
            var r = MessageBox.Show($"Delete '{_editing.ItemName}'?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            await _vm.DeleteAsync(_editing);
            GridInventory.ItemsSource = null;
            GridInventory.ItemsSource = _vm.Items;
            _editing = null;
        }
    }
}
