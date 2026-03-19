using CoffeeShop.Models;
using CoffeeShop.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CoffeeShop.Views
{
    public partial class OrderPage : Page
    {
        private readonly OrderViewModel _vm = new();
        private bool   _ready;           // true only AFTER InitializeComponent + Loaded done
        private string _selectedCategory = "All";
        private Order? _selectedOrder;

        private static readonly Dictionary<string, string> CatEmoji = new()
        {
            {"Hot Drinks","☕"},{"Cold Drinks","🧊"},{"Food","🥐"},
            {"Desserts","🍰"},{"Merchandise","🛍️"},{"All","🍽️"}
        };

        public OrderPage()
        {
            InitializeComponent();
            // Defer everything to Loaded — controls are guaranteed to exist then
            Loaded += async (s, e) =>
            {
                try
                {
                    await _vm.LoadAsync();

                    // Bind controls
                    CmbTable.ItemsSource = _vm.Tables;
                    BuildCategoryPills();
                    BuildMenuCards(_vm.MenuItems.ToList());
                    RefreshCart();

                    // Show New Order tab by default
                    PanelNewOrder.Visibility     = Visibility.Visible;
                    PanelAllOrders.Visibility    = Visibility.Collapsed;
                    PanelOrderActions.Visibility = Visibility.Collapsed;

                    _ready = true;   // NOW safe to handle events
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Load error:\n{ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };
        }

        // ── Tab switching — ONLY fires logic when _ready ─────────────────────
        private void Tab_Checked(object sender, RoutedEventArgs e)
        {
            if (!_ready) return;   // called during InitializeComponent — ignore

            bool isNew = TabNewOrder.IsChecked == true;
            PanelNewOrder.Visibility     = isNew ? Visibility.Visible   : Visibility.Collapsed;
            PanelAllOrders.Visibility    = isNew ? Visibility.Collapsed : Visibility.Visible;
            PanelOrderActions.Visibility = Visibility.Collapsed;
            _selectedOrder = null;

            if (!isNew) BindOrdersGrid();
        }

        // ── Orders grid ───────────────────────────────────────────────────────
        private void BindOrdersGrid()
        {
            if (!_ready || GridOrders == null) return;
            var filter = (CmbStatusFilter?.SelectedItem as ComboBoxItem)?
                         .Content?.ToString() ?? "All Orders";
            var list = _vm.AllOrders.AsEnumerable();
            if (filter != "All Orders") list = list.Where(o => o.Status == filter);
            GridOrders.ItemsSource = list.ToList();
        }

        // StatusFilter fires during InitializeComponent — guard with _ready
        private void StatusFilter_Changed(object sender, SelectionChangedEventArgs e)
        { if (_ready) BindOrdersGrid(); }

        private async void RefreshOrders_Click(object sender, RoutedEventArgs e)
        {
            await _vm.LoadAsync();
            BindOrdersGrid();
        }

        private void GridOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_ready) return;
            if (GridOrders.SelectedItem is Order o)
            {
                _selectedOrder = o;
                TxtSelectedOrder.Text       = $"#{o.OrderNumber}  —  {o.Status}  —  {o.PaymentStatus}";
                TxtSelectedOrderDetail.Text = $"Total: ${o.TotalAmount:F2}  |  {o.OrderType}  |  {o.CreatedAt:dd MMM HH:mm}";
                PanelOrderActions.Visibility = Visibility.Visible;
            }
            else
            {
                PanelOrderActions.Visibility = Visibility.Collapsed;
                _selectedOrder = null;
            }
        }

        // ── Order action buttons ──────────────────────────────────────────────
        private async void SetPending_Click(object s, RoutedEventArgs e)   => await UpdateStatus("Pending");
        private async void SetPreparing_Click(object s, RoutedEventArgs e) => await UpdateStatus("Preparing");
        private async void SetReady_Click(object s, RoutedEventArgs e)     => await UpdateStatus("Ready");
        private async void MarkPaidCash_Click(object s, RoutedEventArgs e) => await MarkPaid("Cash");
        private async void MarkPaidCard_Click(object s, RoutedEventArgs e) => await MarkPaid("Card");

        private async System.Threading.Tasks.Task UpdateStatus(string status)
        {
            if (_selectedOrder == null) return;
            await _vm.UpdateStatusAsync(_selectedOrder, status);
            await _vm.LoadAsync();
            BindOrdersGrid();
            PanelOrderActions.Visibility = Visibility.Collapsed;
            _selectedOrder = null;
        }

        private async System.Threading.Tasks.Task MarkPaid(string method)
        {
            if (_selectedOrder == null) return;
            if (_selectedOrder.PaymentStatus == "Paid")
            {
                MessageBox.Show("This order is already paid.", "Info",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            await _vm.MarkPaidAsync(_selectedOrder, method);
            await _vm.LoadAsync();
            BindOrdersGrid();
            // Refresh table dropdown so freed table shows Available
            CmbTable.ItemsSource = _vm.Tables;
            PanelOrderActions.Visibility = Visibility.Collapsed;
            _selectedOrder = null;
            MessageBox.Show($"✅ Order marked as Paid ({method}).\nTable is now Available.",
                "Payment Successful", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ── Category pills ────────────────────────────────────────────────────
        private void BuildCategoryPills()
        {
            if (PanelCategories == null) return;
            PanelCategories.Children.Clear();
            var cats = new[] { "All" }.Concat(
                _vm.MenuItems.Select(m => m.Category?.Name ?? "Other")
                             .Distinct().OrderBy(x => x));
            foreach (var cat in cats)
            {
                bool active = cat == _selectedCategory;
                var pill = new Border
                {
                    CornerRadius    = new CornerRadius(20),
                    Padding         = new Thickness(14, 7, 14, 7),
                    Margin          = new Thickness(0, 0, 8, 0),
                    Cursor          = Cursors.Hand,
                    Background      = active
                        ? new SolidColorBrush(Color.FromRgb(0xC8, 0x72, 0x0A))
                        : new SolidColorBrush(Colors.White),
                    BorderBrush     = active
                        ? new SolidColorBrush(Color.FromRgb(0xC8, 0x72, 0x0A))
                        : new SolidColorBrush(Color.FromRgb(0xE0, 0xD0, 0xC0)),
                    BorderThickness = new Thickness(1.5),
                    Tag             = cat
                };
                var emoji = CatEmoji.TryGetValue(cat, out var em) ? em : "🍵";
                pill.Child = new TextBlock
                {
                    Text       = $"{emoji} {cat}",
                    FontSize   = 12,
                    FontWeight = active ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = active
                        ? new SolidColorBrush(Colors.White)
                        : new SolidColorBrush(Color.FromRgb(0x7A, 0x5C, 0x44))
                };
                var captured = cat;
                pill.MouseLeftButtonUp += (s, ev) =>
                {
                    _selectedCategory = captured;
                    BuildCategoryPills();
                    FilterAndBuild();
                };
                PanelCategories.Children.Add(pill);
            }
        }

        private void FilterAndBuild()
        {
            var term  = TxtSearch?.Text?.Trim().ToLower() ?? "";
            var items = _vm.MenuItems.AsEnumerable();
            if (_selectedCategory != "All")
                items = items.Where(m => m.Category?.Name == _selectedCategory);
            if (!string.IsNullOrWhiteSpace(term))
                items = items.Where(m => m.Name != null &&
                                         m.Name.ToLower().Contains(term));
            BuildMenuCards(items.ToList());
        }

        private static string GetItemEmoji(CoffeeMenuItem item) =>
            item.Category?.Name switch
            {
                "Hot Drinks"  => item.Name.Contains("Latte") ? "🥛" :
                                 item.Name.Contains("Mocha") ? "🍫" : "☕",
                "Cold Drinks" => item.Name.Contains("Frap")  ? "🥤" : "🧊",
                "Food"        => item.Name.Contains("Avocado") ? "🥑" : "🥐",
                "Desserts"    => item.Name.Contains("Cake")  ? "🎂" :
                                 item.Name.Contains("Muffin") ? "🧁" : "🍰",
                "Merchandise" => "🛍️",
                _             => "☕"
            };

        private void BuildMenuCards(IEnumerable<CoffeeMenuItem> items)
        {
            if (PanelMenu == null) return;
            PanelMenu.Children.Clear();
            foreach (var item in items)
            {
                if (item == null) continue;
                var card = new Border
                {
                    Width = 148, Height = 155,
                    Margin          = new Thickness(0, 0, 12, 12),
                    Background      = new SolidColorBrush(Colors.White),
                    CornerRadius    = new CornerRadius(12),
                    BorderBrush     = new SolidColorBrush(Color.FromRgb(0xE0, 0xD0, 0xC0)),
                    BorderThickness = new Thickness(1.5),
                    Cursor          = Cursors.Hand
                };
                card.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Color.FromRgb(0xC8, 0x72, 0x0A),
                    BlurRadius = 8, ShadowDepth = 1, Opacity = 0.07
                };
                var sp = new StackPanel { Margin = new Thickness(12, 12, 12, 10) };
                var ec = new Border
                {
                    Width  = 40, Height = 40,
                    CornerRadius = new CornerRadius(12),
                    Background   = new SolidColorBrush(Color.FromRgb(0xFD, 0xE8, 0xC8)),
                    Margin       = new Thickness(0, 0, 0, 7),
                    HorizontalAlignment = HorizontalAlignment.Left
                };
                ec.Child = new TextBlock
                {
                    Text = GetItemEmoji(item), FontSize = 20,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center
                };
                sp.Children.Add(ec);
                sp.Children.Add(new TextBlock
                {
                    Text         = item.Name ?? "",
                    FontSize     = 12, FontWeight = FontWeights.SemiBold,
                    Foreground   = new SolidColorBrush(Color.FromRgb(0x2B, 0x18, 0x10)),
                    TextWrapping = TextWrapping.Wrap, MaxHeight = 32
                });
                sp.Children.Add(new TextBlock
                {
                    Text       = item.Category?.Name ?? "",
                    Foreground = new SolidColorBrush(Color.FromRgb(0xAA, 0x8C, 0x76)),
                    FontSize   = 10, Margin = new Thickness(0, 2, 0, 0)
                });
                sp.Children.Add(new TextBlock
                {
                    Text       = $"${item.Price:F2}",
                    Foreground = new SolidColorBrush(Color.FromRgb(0xC8, 0x72, 0x0A)),
                    FontSize   = 15, FontWeight = FontWeights.Bold,
                    Margin     = new Thickness(0, 5, 0, 0)
                });
                card.Child = sp;
                card.MouseEnter += (s, ev) =>
                {
                    ((Border)s).BorderBrush = new SolidColorBrush(Color.FromRgb(0xC8, 0x72, 0x0A));
                    ((Border)s).Background  = new SolidColorBrush(Color.FromRgb(0xFF, 0xF8, 0xF0));
                };
                card.MouseLeave += (s, ev) =>
                {
                    ((Border)s).BorderBrush = new SolidColorBrush(Color.FromRgb(0xE0, 0xD0, 0xC0));
                    ((Border)s).Background  = new SolidColorBrush(Colors.White);
                };
                var ci = item;
                card.MouseLeftButtonUp += (s, ev) => { _vm.AddToCart(ci); RefreshCart(); };
                PanelMenu.Children.Add(card);
            }
        }

        // ── Cart ─────────────────────────────────────────────────────────────
        private void RefreshCart()
        {
            if (ListCart == null) return;
            ListCart.ItemsSource = null;
            ListCart.ItemsSource = _vm.CurrentCart;
            int count = _vm.CurrentCart.Count;
            if (PanelEmptyCart != null)
                PanelEmptyCart.Visibility = count == 0
                    ? Visibility.Visible : Visibility.Collapsed;
            if (TxtCartCount != null)
                TxtCartCount.Text = $"{count} item{(count == 1 ? "" : "s")}";
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            if (TxtSubtotal == null || TxtTax == null || TxtTotal == null) return;
            var sub = _vm.CartTotal;
            var tax = sub * 0.05m;
            TxtSubtotal.Text = $"${sub:F2}";
            TxtTax.Text      = $"${tax:F2}";
            TxtTotal.Text    = $"${sub + tax:F2}";
        }

        // ── Order type ────────────────────────────────────────────────────────
        private void SetOrderTypeUI(string type)
        {
            if (!_ready) return;
            _vm.SelectedOrderType = type;
            var accent = new SolidColorBrush(Color.FromRgb(0xC8, 0x72, 0x0A));
            var muted  = new SolidColorBrush(Color.FromRgb(0xFD, 0xE8, 0xC8));
            var normal = new SolidColorBrush(Color.FromRgb(0xF0, 0xE8, 0xDC));
            var border = new SolidColorBrush(Color.FromRgb(0xE0, 0xD0, 0xC0));
            BtnDineIn.Background    = type == "DineIn"    ? muted  : normal;
            BtnDineIn.BorderBrush   = type == "DineIn"    ? accent : border;
            BtnTakeaway.Background  = type == "Takeaway"  ? muted  : normal;
            BtnTakeaway.BorderBrush = type == "Takeaway"  ? accent : border;
            BtnDelivery.Background  = type == "Delivery"  ? muted  : normal;
            BtnDelivery.BorderBrush = type == "Delivery"  ? accent : border;
        }

        private void OrderTypeDineIn_Click(object s, MouseButtonEventArgs e)    => SetOrderTypeUI("DineIn");
        private void OrderTypeTakeaway_Click(object s, MouseButtonEventArgs e)  => SetOrderTypeUI("Takeaway");
        private void OrderTypeDelivery_Click(object s, MouseButtonEventArgs e)  => SetOrderTypeUI("Delivery");

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        { if (_ready) FilterAndBuild(); }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).Tag is OrderItem oi) { _vm.RemoveFromCart(oi); RefreshCart(); }
        }

        private async void PlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _vm.SelectedTable = CmbTable.SelectedItem as ShopTable;
                if (_vm.SelectedOrderType == "DineIn" && _vm.SelectedTable == null)
                {
                    MessageBox.Show("Please select a table for Dine In orders.",
                        "No Table Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var ok = await _vm.PlaceOrderAsync();
                if (ok)
                {
                    RefreshCart();
                    CmbTable.ItemsSource = _vm.Tables;
                    MessageBox.Show("✅ Order placed! Table marked Occupied.", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Cart is empty. Add items first.", "Empty Cart",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error placing order:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e)
        {
            _vm.CurrentCart.Clear();
            _vm.CartTotal = 0;
            RefreshCart();
        }
    }
}
