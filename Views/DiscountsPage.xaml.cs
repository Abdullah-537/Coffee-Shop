using CoffeeShop.Data;
using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeShop.Views
{
    public partial class DiscountsPage : Page
    {
        private CoffeeShopDbContext NewDb() => new();
        private Discount? _editing;

        public DiscountsPage()
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadAsync();
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            using var db = NewDb();
            var list = await db.Discounts.OrderByDescending(d => d.IsActive).ToListAsync();
            GridDisc.ItemsSource = list;
            TxtCount.Text = $"{list.Count} promo codes";
        }

        private void Grid_SelectionChanged(object s, SelectionChangedEventArgs e)
        {
            if (GridDisc.SelectedItem is Discount d) PopulateForm(d);
        }

        private void PopulateForm(Discount d)
        {
            _editing = d;
            TxtFormTitle.Text = d.Name;
            TxtName.Text      = d.Name;
            TxtCode.Text      = d.Code;
            TxtValue.Text     = d.Value.ToString("F2");
            TxtMinOrder.Text  = d.MinOrderAmount?.ToString("F2") ?? "";
            TxtMaxUses.Text   = d.MaxUses?.ToString() ?? "";
            TxtDesc.Text      = d.Description ?? "";
            ChkActive.IsChecked = d.IsActive;
            DpFrom.SelectedDate = d.ValidFrom;
            DpTo.SelectedDate   = d.ValidTo;
            foreach (ComboBoxItem item in CmbType.Items)
                if (item.Content.ToString() == d.Type) { CmbType.SelectedItem = item; break; }
        }

        private void AddNew_Click(object s, RoutedEventArgs e)
        {
            _editing = null;
            TxtFormTitle.Text = "New Discount";
            TxtName.Text = TxtCode.Text = TxtValue.Text = TxtMinOrder.Text =
            TxtMaxUses.Text = TxtDesc.Text = "";
            ChkActive.IsChecked = true;
            CmbType.SelectedIndex = 0;
            DpFrom.SelectedDate = DpTo.SelectedDate = null;
        }

        private async void Save_Click(object s, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) || string.IsNullOrWhiteSpace(TxtCode.Text))
            { MessageBox.Show("Name and Code are required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!decimal.TryParse(TxtValue.Text, out var val))
            { MessageBox.Show("Enter a valid value.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            var disc = _editing ?? new Discount();
            disc.Name        = TxtName.Text.Trim().ToUpper();
            disc.Code        = TxtCode.Text.Trim().ToUpper();
            disc.Type        = (CmbType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Percent";
            disc.Value       = val;
            disc.IsActive    = ChkActive.IsChecked == true;
            disc.Description = TxtDesc.Text.Trim();
            disc.ValidFrom   = DpFrom.SelectedDate;
            disc.ValidTo     = DpTo.SelectedDate;
            if (decimal.TryParse(TxtMinOrder.Text, out var min)) disc.MinOrderAmount = min;
            if (int.TryParse(TxtMaxUses.Text, out var max)) disc.MaxUses = max;

            using var db = NewDb();
            if (disc.DiscountID == 0) db.Discounts.Add(disc);
            else db.Discounts.Update(disc);
            await db.SaveChangesAsync();
            await LoadAsync();
            MessageBox.Show("✅ Discount saved.", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void Delete_Click(object s, RoutedEventArgs e)
        {
            if (_editing == null || _editing.DiscountID == 0) return;
            if (MessageBox.Show($"Delete '{_editing.Name}'?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            using var db = NewDb();
            db.Discounts.Remove(_editing);
            await db.SaveChangesAsync();
            _editing = null; await LoadAsync();
        }
    }
}
