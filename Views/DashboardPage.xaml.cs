using CoffeeShop.Helpers;
using CoffeeShop.ViewModels;
using System;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace CoffeeShop.Views
{
    public partial class DashboardPage : Page
    {
        private readonly DashboardViewModel _vm = new();

        public DashboardPage()
        {
            InitializeComponent();
            TxtGreeting.Text = _vm.Greeting;

            Loaded += async (s, e) =>
            {
                await _vm.LoadAsync();
                ShowRoleDashboard();

                // Animate in
                var sb = (Storyboard)Resources["SlideIn"];
                Storyboard.SetTarget(sb, RootGrid);
                sb.Begin();
            };
        }

        private void ShowRoleDashboard()
        {
            if (AppSession.IsManager)
                ShowManagerDashboard();
            else
                ShowStaffDashboard();
        }

        // ── MANAGER DASHBOARD ─────────────────────────────────────────────────
        private void ShowManagerDashboard()
        {
            PanelManager.Visibility = System.Windows.Visibility.Visible;
            PanelStaff.Visibility   = System.Windows.Visibility.Collapsed;

            TxtSubGreeting.Text = "Here's your complete shop overview for today.";

            TxtRevenue.Text   = $"${_vm.TodayRevenue:F2}";
            TxtOrders.Text    = _vm.TodayOrders.ToString();
            TxtCustomers.Text = _vm.TotalCustomers.ToString();
            TxtLowStock.Text  = _vm.LowStockCount.ToString();

            TxtActiveCount.Text = _vm.ActiveOrders.Count.ToString();
            GridActiveOrders.ItemsSource = _vm.ActiveOrders;
        }

        // ── STAFF DASHBOARD ───────────────────────────────────────────────────
        private void ShowStaffDashboard()
        {
            PanelManager.Visibility = System.Windows.Visibility.Collapsed;
            PanelStaff.Visibility   = System.Windows.Visibility.Visible;

            // Shift time = app start time as proxy
            TxtShiftTime.Text = DateTime.Now.ToString("hh:mm tt");

            // My orders today (by this employee)
            var myOrders = _vm.ActiveOrders
                .Where(o => o.EmployeeID == AppSession.CurrentUser?.EmployeeID)
                .Count();
            TxtStaffOrders.Text = myOrders.ToString();
            TxtStaffActive.Text = _vm.ActiveOrders.Count.ToString();

            GridStaffOrders.ItemsSource = _vm.ActiveOrders;

            // Role-specific tip banner
            (TxtRoleTipIcon.Text,
             TxtRoleTipTitle.Text,
             TxtRoleTipDesc.Text,
             TxtSubGreeting.Text) = AppSession.Role switch
            {
                "Barista" => (
                    "☕",
                    "Barista Station",
                    "You can place orders and manage inventory. Use the Orders tab to view and update order status.",
                    "Welcome! Your active orders are shown below. Keep the queue moving."),
                "Cashier" => (
                    "💳",
                    "Cashier Station",
                    "You can place orders and process payments. Use 'All Orders' to mark orders as paid.",
                    "Welcome! Process orders and handle payments efficiently."),
                "Waiter" => (
                    "🍽️",
                    "Waiter Station",
                    "You can take orders and manage table assignments. Check the Tables page for availability.",
                    "Welcome! Check table status and take orders for your section."),
                "Kitchen" => (
                    "👨‍🍳",
                    "Kitchen Display",
                    "View incoming orders and update their status as you prepare them. Use 'All Orders' to mark Preparing and Ready.",
                    "Welcome! Keep an eye on incoming orders and update status promptly."),
                _ => (
                    "👤",
                    "Staff Dashboard",
                    "Use the navigation to access your permitted features.",
                    "Welcome to your shift!")
            };
        }
    }
}
