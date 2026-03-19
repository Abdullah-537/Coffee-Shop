using CoffeeShop.Models;
using CoffeeShop.Repositories;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CoffeeShop.Views
{
    public partial class TablesPage : Page
    {
        private readonly TableRepository _repo = new();
        private List<ShopTable> _tables = new();
        private ShopTable? _editing;

        public TablesPage()
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadAsync();
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            _tables = await _repo.GetAllAsync();
            BuildVisualGrid();
        }

        private void BuildVisualGrid()
        {
            PanelTables.Children.Clear();
            foreach (var t in _tables)
            {
                var bg = t.Status switch
                {
                    "Occupied"  => Color.FromRgb(0x3D, 0x20, 0x08),
                    "Reserved"  => Color.FromRgb(0x2C, 0x1F, 0x06),
                    _           => Color.FromRgb(0x0D, 0x2B, 0x18)
                };
                var accent = t.Status switch
                {
                    "Occupied"  => Color.FromRgb(0xC8, 0x86, 0x0A),
                    "Reserved"  => Color.FromRgb(0x8B, 0x5E, 0x08),
                    _           => Color.FromRgb(0x27, 0xAE, 0x60)
                };

                var card = new Border
                {
                    Width           = 140,
                    Height          = 120,
                    Margin          = new Thickness(0, 0, 12, 12),
                    Background      = new SolidColorBrush(bg),
                    CornerRadius    = new CornerRadius(10),
                    BorderBrush     = new SolidColorBrush(accent),
                    BorderThickness = new Thickness(2),
                    Cursor          = Cursors.Hand,
                    Tag             = t
                };

                var sp = new StackPanel { Margin = new Thickness(14), VerticalAlignment = VerticalAlignment.Center };

                sp.Children.Add(new TextBlock
                {
                    Text       = $"Table {t.TableNumber}",
                    FontSize   = 16,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(0xF5, 0xEC, 0xD7))
                });
                sp.Children.Add(new TextBlock
                {
                    Text       = $"🪑 {t.Capacity} seats",
                    FontSize   = 12,
                    Foreground = new SolidColorBrush(Color.FromRgb(0xA8, 0x90, 0x70)),
                    Margin     = new Thickness(0, 4, 0, 0)
                });
                if (!string.IsNullOrWhiteSpace(t.Location))
                    sp.Children.Add(new TextBlock
                    {
                        Text       = t.Location,
                        FontSize   = 11,
                        Foreground = new SolidColorBrush(Color.FromRgb(0x6B, 0x50, 0x40)),
                        Margin     = new Thickness(0, 2, 0, 0)
                    });

                var statusBadge = new Border
                {
                    Background      = new SolidColorBrush(accent),
                    CornerRadius    = new CornerRadius(4),
                    Padding         = new Thickness(6, 2, 6, 2),
                    Margin          = new Thickness(0, 8, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left
                };
                statusBadge.Child = new TextBlock
                {
                    Text       = t.Status,
                    FontSize   = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Colors.Black)
                };
                sp.Children.Add(statusBadge);

                card.Child = sp;
                card.MouseLeftButtonUp += (s, e) =>
                {
                    if (((Border)s).Tag is ShopTable tbl) PopulateForm(tbl);
                };

                PanelTables.Children.Add(card);
            }
        }

        private void PopulateForm(ShopTable t)
        {
            _editing          = t;
            TxtFormTitle.Text = $"Edit Table {t.TableNumber}";
            TxtNumber.Text    = t.TableNumber.ToString();
            TxtCapacity.Text  = t.Capacity.ToString();
            TxtLocation.Text  = t.Location ?? "";
            foreach (ComboBoxItem item in CmbStatus.Items)
                if (item.Content.ToString() == t.Status) { CmbStatus.SelectedItem = item; break; }
        }

        private void AddNew_Click(object sender, RoutedEventArgs e)
        {
            _editing = new ShopTable();
            TxtFormTitle.Text = "New Table";
            TxtNumber.Text = TxtCapacity.Text = TxtLocation.Text = "";
            CmbStatus.SelectedIndex = 0;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => _ = LoadAsync();

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null) { MessageBox.Show("Select or create a table first."); return; }
            if (!int.TryParse(TxtNumber.Text, out var num))
            { MessageBox.Show("Enter a valid table number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            _editing.TableNumber = num;
            _editing.Location    = TxtLocation.Text.Trim();
            _editing.Status      = (CmbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Available";
            if (int.TryParse(TxtCapacity.Text, out var cap)) _editing.Capacity = cap;

            if (_editing.TableID == 0) await _repo.AddAsync(_editing);
            else await _repo.UpdateAsync(_editing);

            await LoadAsync();
            MessageBox.Show("Table saved.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null || _editing.TableID == 0) return;
            var r = MessageBox.Show($"Delete Table {_editing.TableNumber}?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            await _repo.DeleteAsync(_editing);
            _editing = null;
            await LoadAsync();
        }
    }
}
