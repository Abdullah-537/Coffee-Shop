using CoffeeShop.Models;
using CoffeeShop.ViewModels;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace CoffeeShop.Views
{
    public partial class MenuPage : Page
    {
        private readonly MenuViewModel _vm;
        private CoffeeMenuItem? _editing;
        private string _selectedCat = "All";

        public MenuPage()
        {
            InitializeComponent();
            _vm = new MenuViewModel();
            Loaded += async (s, e) =>
            {
                await LoadAsync();
                // Trigger slide-in animation
                var sb = (Storyboard)Resources["SlideIn"];
                Storyboard.SetTarget(sb, RootGrid);
                sb.Begin();
            };
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            await _vm.LoadAsync();
            GridItems.ItemsSource = _vm.MenuItems;
            CmbCat.ItemsSource    = _vm.Categories;
            TxtItemCount.Text     = $"{_vm.MenuItems.Count} items in menu";
            BuildCatTabs();
        }

        private void BuildCatTabs()
        {
            PanelCatTabs.Children.Clear();
            var cats = new[] { "All" }.Concat(
                _vm.MenuItems.Select(m => m.Category?.Name ?? "Other")
                             .Distinct().OrderBy(x => x));
            foreach (var cat in cats)
            {
                var isActive = cat == _selectedCat;
                var tab = new Border
                {
                    CornerRadius    = new CornerRadius(20),
                    Padding         = new Thickness(16, 7, 16, 7),
                    Margin          = new Thickness(0, 0, 8, 0),
                    Cursor          = Cursors.Hand,
                    Background      = isActive
                        ? new SolidColorBrush(Color.FromRgb(0xC8, 0x72, 0x0A))
                        : new SolidColorBrush(Colors.White),
                    BorderBrush     = isActive
                        ? new SolidColorBrush(Color.FromRgb(0xC8, 0x72, 0x0A))
                        : new SolidColorBrush(Color.FromRgb(0xE0, 0xD0, 0xC0)),
                    BorderThickness = new Thickness(1.5),
                    Tag             = cat
                };
                var emoji = cat switch
                {
                    "Hot Drinks"  => "☕",
                    "Cold Drinks" => "🧊",
                    "Food"        => "🥐",
                    "Desserts"    => "🍰",
                    "Merchandise" => "🛍️",
                    "All"         => "🍽️",
                    _             => "🍵"
                };
                tab.Child = new TextBlock
                {
                    Text       = $"{emoji} {cat}",
                    FontSize   = 12,
                    FontWeight = isActive ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = isActive
                        ? new SolidColorBrush(Colors.White)
                        : new SolidColorBrush(Color.FromRgb(0x7A, 0x5C, 0x44))
                };
                var captured = cat;
                tab.MouseLeftButtonUp += (s, e) =>
                {
                    _selectedCat = captured;
                    BuildCatTabs();
                    ApplyFilter();
                };
                PanelCatTabs.Children.Add(tab);
            }
        }

        private void ApplyFilter()
        {
            var term = TxtSearch.Text.Trim().ToLower();
            var items = _vm.MenuItems.AsEnumerable();
            if (_selectedCat != "All")
                items = items.Where(m => m.Category?.Name == _selectedCat);
            if (!string.IsNullOrWhiteSpace(term))
                items = items.Where(m => m.Name.ToLower().Contains(term) ||
                    (m.Category?.Name.ToLower().Contains(term) ?? false));
            GridItems.ItemsSource = null;
            GridItems.ItemsSource = items.ToList();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void GridItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridItems.SelectedItem is CoffeeMenuItem item) PopulateForm(item);
        }

        private void PopulateForm(CoffeeMenuItem item)
        {
            _editing = item;
            TxtFormTitle.Text     = item.Name;
            TxtFormEmoji.Text     = GetEmoji(item);
            TxtName.Text          = item.Name;
            TxtDesc.Text          = item.Description ?? "";
            TxtPrice.Text         = item.Price.ToString("F2");
            TxtCost.Text          = item.CostPrice.ToString("F2");
            ChkAvailable.IsChecked = item.IsAvailable;
            foreach (var c in _vm.Categories)
                if (c.CategoryID == item.CategoryID) { CmbCat.SelectedItem = c; break; }
        }

        private static string GetEmoji(CoffeeMenuItem item) =>
            item.Category?.Name switch
            {
                "Hot Drinks"  => "☕",
                "Cold Drinks" => "🧊",
                "Food"        => "🥐",
                "Desserts"    => "🍰",
                "Merchandise" => "🛍️",
                _             => "☕"
            };

        private void AddNew_Click(object sender, RoutedEventArgs e)
        {
            _editing = new CoffeeMenuItem();
            TxtFormTitle.Text     = "New Item";
            TxtFormEmoji.Text     = "✨";
            TxtName.Text          = TxtDesc.Text = TxtPrice.Text = TxtCost.Text = "";
            ChkAvailable.IsChecked = true;
            if (_vm.Categories.Count > 0) CmbCat.SelectedIndex = 0;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null) { MessageBox.Show("Select or create an item first."); return; }
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            { MessageBox.Show("Item name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!decimal.TryParse(TxtPrice.Text, out var price) ||
                !decimal.TryParse(TxtCost.Text,  out var cost))
            { MessageBox.Show("Enter valid numeric price values.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            _editing.Name        = TxtName.Text.Trim();
            _editing.Description = TxtDesc.Text.Trim();
            _editing.Price       = price;
            _editing.CostPrice   = cost;
            _editing.IsAvailable = ChkAvailable.IsChecked == true;
            if (CmbCat.SelectedItem is Category cat)
            { _editing.CategoryID = cat.CategoryID; _editing.Category = null; }

            await _vm.SaveItemAsync(_editing);
            GridItems.ItemsSource = null;
            GridItems.ItemsSource = _vm.MenuItems;
            TxtItemCount.Text     = $"{_vm.MenuItems.Count} items in menu";
            BuildCatTabs();
            MessageBox.Show("✅ Item saved successfully.", "Saved",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null || _editing.ItemID == 0) return;
            if (MessageBox.Show($"Delete '{_editing.Name}'?", "Confirm Delete",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            await _vm.DeleteItemAsync(_editing);
            GridItems.ItemsSource = null;
            GridItems.ItemsSource = _vm.MenuItems;
            TxtItemCount.Text     = $"{_vm.MenuItems.Count} items in menu";
            BuildCatTabs();
            _editing = null; TxtFormTitle.Text = "Select an item"; TxtFormEmoji.Text = "☕";
        }
    }
}
