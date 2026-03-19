using CoffeeShop.Data;
using CoffeeShop.Models;
using CoffeeShop.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeShop.Views
{
    public partial class ReportsPage : Page
    {
        private readonly ReportsViewModel _vm = new();
        private CoffeeShopDbContext NewDb() => new();
        private bool _ready;

        public ReportsPage()
        {
            InitializeComponent();
            DpFrom.SelectedDate = DateTime.Today.AddDays(-30);
            DpTo.SelectedDate   = DateTime.Today;
            Loaded += async (s, e) => { await LoadAsync(); _ready = true; };
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            if (DpFrom.SelectedDate.HasValue) _vm.FromDate = DpFrom.SelectedDate.Value;
            if (DpTo.SelectedDate.HasValue)   _vm.ToDate   = DpTo.SelectedDate.Value;
            await _vm.LoadAsync();

            TxtPeriod.Text   = $"{_vm.FromDate:dd MMM yyyy} — {_vm.ToDate:dd MMM yyyy}";
            TxtRevenue.Text  = $"${_vm.TotalRevenue:F2}";
            TxtExpenses.Text = $"${_vm.TotalExpenses:F2}";
            TxtProfit.Text   = $"${_vm.NetProfit:F2}";
            TxtOrders.Text   = _vm.TotalOrders.ToString();
            TxtAvgOrder.Text = _vm.TotalOrders > 0
                ? $"${_vm.TotalRevenue / _vm.TotalOrders:F2}" : "$0.00";

            GridOrders.ItemsSource   = _vm.Orders;
            GridExpenses.ItemsSource = _vm.Expenses;

            // Top items
            var topItems = _vm.Orders
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.CoffeeMenuItem != null)
                .GroupBy(oi => new { oi.CoffeeMenuItem!.Name, Cat = oi.CoffeeMenuItem.Category?.Name ?? "" })
                .Select(g => new
                {
                    Item     = g.Key.Name,
                    Category = g.Key.Cat,
                    QtySold  = g.Sum(x => x.Quantity),
                    Revenue  = g.Sum(x => x.SubTotal)
                })
                .OrderByDescending(x => x.QtySold)
                .Select((x, i) => new { Rank = $"#{i+1}", x.Item, x.Category,
                    QtySold = x.QtySold, Revenue = $"${x.Revenue:F2}" })
                .ToList();
            GridTopItems.ItemsSource = topItems;

            // Payments breakdown
            var payments = _vm.Orders
                .Where(o => o.PaymentStatus == "Paid" && !string.IsNullOrEmpty(o.PaymentMethod))
                .GroupBy(o => o.PaymentMethod!)
                .Select(g => new
                {
                    Method  = g.Key,
                    Orders  = g.Count(),
                    Revenue = g.Sum(x => x.TotalAmount),
                    Pct     = _vm.TotalRevenue > 0
                        ? $"{g.Sum(x => x.TotalAmount) / _vm.TotalRevenue * 100:F1}%"
                        : "0%"
                })
                .OrderByDescending(x => x.Revenue)
                .Select(x => new
                {
                    x.Method,
                    x.Orders,
                    TotalRevenue = $"${x.Revenue:F2}",
                    x.Pct
                })
                .ToList();
            GridPayments.ItemsSource = payments;
        }

        private void ReportTab_Checked(object sender, RoutedEventArgs e)
        {
            if (!_ready) return;
            PanelOrders.Visibility   = TabOrders.IsChecked   == true ? Visibility.Visible : Visibility.Collapsed;
            PanelExpenses.Visibility = TabExpenses.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
            PanelTopItems.Visibility = TabTopItems.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
            PanelPayments.Visibility = TabPayments.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void Generate_Click(object s, RoutedEventArgs e) => await LoadAsync();

        private async void AddExpense_Click(object s, RoutedEventArgs e)
        {
            var dlg = new ExpenseDialog();
            if (dlg.ShowDialog() == true)
            {
                using var db = NewDb();
                db.Expenses.Add(dlg.Result!);
                await db.SaveChangesAsync();
                await LoadAsync();
            }
        }

        private void ExportCsv_Click(object s, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Filter   = "CSV Files (*.csv)|*.csv",
                FileName = $"BrewCo_Report_{DateTime.Today:yyyyMMdd}.csv"
            };
            if (dlg.ShowDialog() != true) return;

            var sb = new StringBuilder();
            sb.AppendLine("=== BREW & CO SALES REPORT ===");
            sb.AppendLine($"Period: {_vm.FromDate:dd/MM/yyyy} to {_vm.ToDate:dd/MM/yyyy}");
            sb.AppendLine($"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine($"Total Revenue,${_vm.TotalRevenue:F2}");
            sb.AppendLine($"Total Expenses,${_vm.TotalExpenses:F2}");
            sb.AppendLine($"Net Profit,${_vm.NetProfit:F2}");
            sb.AppendLine($"Total Orders,{_vm.TotalOrders}");
            sb.AppendLine();
            sb.AppendLine("Order #,Date,Type,Employee,Total,Payment,Status");
            foreach (var o in _vm.Orders)
                sb.AppendLine($"{o.OrderNumber},{o.CreatedAt:dd/MM/yyyy HH:mm},{o.OrderType}," +
                              $"{o.Employee?.FullName},{o.TotalAmount:F2},{o.PaymentMethod},{o.Status}");

            File.WriteAllText(dlg.FileName, sb.ToString());
            MessageBox.Show($"Report exported!\n{dlg.FileName}", "Export Done",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    // ── Quick Expense Dialog ──────────────────────────────────────────────────
    public class ExpenseDialog : Window
    {
        public Expense? Result { get; private set; }
        private TextBox _title = new(), _amount = new(), _vendor = new(), _notes = new();
        private ComboBox _cat = new();
        private DatePicker _date = new();
        private CheckBox _recurring = new();

        public ExpenseDialog()
        {
            Title = "Add Expense"; Width = 400; Height = 440;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = System.Windows.Media.Brushes.White;
            ResizeMode = ResizeMode.NoResize;

            var sp = new StackPanel { Margin = new Thickness(24) };
            sp.Children.Add(Label("TITLE")); sp.Children.Add(_title);
            foreach (var cat in new[] { "Rent", "Utilities", "Supplies", "Salary", "Marketing", "Maintenance", "Other" })
                _cat.Items.Add(cat);
            _cat.SelectedIndex = 0;
            sp.Children.Add(Label("CATEGORY")); sp.Children.Add(_cat);
            sp.Children.Add(Label("VENDOR")); sp.Children.Add(_vendor);
            sp.Children.Add(Label("AMOUNT ($)")); sp.Children.Add(_amount);
            _date.SelectedDate = DateTime.Today;
            sp.Children.Add(Label("DATE")); sp.Children.Add(_date);
            _recurring.Content = "Recurring expense";
            sp.Children.Add(_recurring);
            sp.Children.Add(Label("NOTES")); sp.Children.Add(_notes);

            var btn = new Button { Content = "Save Expense", Height = 40, Margin = new Thickness(0,16,0,0),
                Background = System.Windows.Media.Brushes.DarkOrange,
                Foreground = System.Windows.Media.Brushes.White, BorderThickness = new Thickness(0) };
            btn.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_title.Text) || !decimal.TryParse(_amount.Text, out var amt))
                { MessageBox.Show("Title and amount required."); return; }
                Result = new Expense
                {
                    Title = _title.Text, Category = _cat.Text, Vendor = _vendor.Text,
                    Amount = amt, Date = _date.SelectedDate ?? DateTime.Today,
                    Notes = _notes.Text, IsRecurring = _recurring.IsChecked == true
                };
                DialogResult = true;
            };
            sp.Children.Add(btn);
            Content = new ScrollViewer { Content = sp };
        }

        private static TextBlock Label(string t) => new()
        {
            Text = t, FontSize = 11, FontWeight = FontWeights.SemiBold,
            Foreground = System.Windows.Media.Brushes.Gray,
            Margin = new Thickness(0, 10, 0, 4)
        };
    }
}
