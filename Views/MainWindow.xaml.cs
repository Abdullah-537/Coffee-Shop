using CoffeeShop.Helpers;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace CoffeeShop.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetupUser();
            ApplyRoleAccess();
            Navigate(new DashboardPage());

            SourceInitialized += (s, e) =>
            {
                var helper = new WindowInteropHelper(this);
                HwndSource.FromHwnd(helper.Handle)?.AddHook(WndProc);
            };
        }

        // ── User info + role badge ────────────────────────────────────────────
        private void SetupUser()
        {
            TxtUserName.Text = AppSession.CurrentUser?.FullName ?? "User";
            TxtUserRole.Text = AppSession.CurrentUser?.Role ?? "";

            // Avatar emoji by role
            TxtUserAvatar.Text = AppSession.Role switch
            {
                "Manager"  => "👑",
                "Barista"  => "☕",
                "Cashier"  => "💳",
                "Waiter"   => "🍽️",
                "Kitchen"  => "👨‍🍳",
                _          => "👤"
            };

            // Role badge color + label
            (string label, string bg) = AppSession.Role switch
            {
                "Manager"  => ("👑 Manager",  "#FFC8720A"),
                "Barista"  => ("☕ Barista",  "#FF1565C0"),
                "Cashier"  => ("💳 Cashier",  "#FF2E7D32"),
                "Waiter"   => ("🍽️ Waiter",   "#FF6A1B9A"),
                "Kitchen"  => ("👨‍🍳 Kitchen",  "#FFB71C1C"),
                _          => ("👤 Staff",    "#FF455A64")
            };
            TxtRoleBadge.Text = label;
            RoleBadge.Background = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(bg));
        }

        // ── Hide nav items the current role cannot access ────────────────────
        private void ApplyRoleAccess()
        {
            // Everyone sees Dashboard and Orders
            NavDashboard.Visibility = Visibility.Visible;
            NavOrders.Visibility    = Visibility.Visible;

            // Menu — manager only
            NavMenu.Visibility = AppSession.CanManageMenu
                ? Visibility.Visible : Visibility.Collapsed;

            // Customers — manager or cashier
            NavCustomers.Visibility = AppSession.CanManageCustomers
                ? Visibility.Visible : Visibility.Collapsed;

            // Employees — manager only
            NavEmployees.Visibility = AppSession.CanManageEmployees
                ? Visibility.Visible : Visibility.Collapsed;

            // Inventory — manager or barista
            NavInventory.Visibility = AppSession.CanManageInventory
                ? Visibility.Visible : Visibility.Collapsed;

            // Reports — manager only
            NavReports.Visibility = AppSession.CanViewReports
                ? Visibility.Visible : Visibility.Collapsed;

            // Tables — manager or waiter
            NavTables.Visibility = AppSession.CanManageTables
                ? Visibility.Visible : Visibility.Collapsed;

            // Reservations — manager or waiter
            NavReservations.Visibility = AppSession.CanManageTables
                ? Visibility.Visible : Visibility.Collapsed;

            // Attendance — manager only
            NavAttendance.Visibility = AppSession.IsManager
                ? Visibility.Visible : Visibility.Collapsed;

            // Discounts — manager only
            NavDiscounts.Visibility = AppSession.IsManager
                ? Visibility.Visible : Visibility.Collapsed;
        }

        // ── Nav routing ───────────────────────────────────────────────────────
        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (MainFrame == null) return;

            if      (NavDashboard.IsChecked == true) Navigate(new DashboardPage());
            else if (NavOrders.IsChecked    == true) Navigate(new OrderPage());
            else if (NavMenu.IsChecked      == true && AppSession.CanManageMenu)
                Navigate(new MenuPage());
            else if (NavCustomers.IsChecked == true && AppSession.CanManageCustomers)
                Navigate(new CustomersPage());
            else if (NavEmployees.IsChecked == true && AppSession.CanManageEmployees)
                Navigate(new EmployeesPage());
            else if (NavInventory.IsChecked == true && AppSession.CanManageInventory)
                Navigate(new InventoryPage());
            else if (NavReports.IsChecked   == true && AppSession.CanViewReports)
                Navigate(new ReportsPage());
            else if (NavTables.IsChecked       == true && AppSession.CanManageTables)
                Navigate(new TablesPage());
            else if (NavReservations.IsChecked == true && AppSession.CanManageTables)
                Navigate(new ReservationsPage());
            else if (NavAttendance.IsChecked   == true && AppSession.IsManager)
                Navigate(new AttendancePage());
            else if (NavDiscounts.IsChecked    == true && AppSession.IsManager)
                Navigate(new DiscountsPage());
        }

        private void Navigate(Page page) => MainFrame.Navigate(page);

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            AppSession.Logout();
            new LoginWindow().Show();
            Close();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e) =>
            Application.Current.Shutdown();

        private void MinimizeBtn_Click(object sender, RoutedEventArgs e) =>
            WindowState = WindowState.Minimized;

        // ── Native resize for borderless window ───────────────────────────────
        private const int WM_NCHITTEST = 0x0084;
        private const int HTLEFT=10, HTRIGHT=11, HTTOP=12;
        private const int HTTOPLEFT=13, HTTOPRIGHT=14;
        private const int HTBOTTOM=15, HTBOTTOMLEFT=16, HTBOTTOMRIGHT=17;
        private const int ResizeBorder = 6;

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam,
                               IntPtr lParam, ref bool handled)
        {
            if (msg == WM_NCHITTEST)
            {
                var pos    = new Point(
                    (short)(lParam.ToInt32() & 0xFFFF),
                    (short)(lParam.ToInt32() >> 16));
                var screen = PointFromScreen(pos);
                double w = ActualWidth, h = ActualHeight, x = screen.X, y = screen.Y;

                if (x <= ResizeBorder && y <= ResizeBorder)         { handled=true; return (IntPtr)HTTOPLEFT; }
                if (x >= w-ResizeBorder && y <= ResizeBorder)       { handled=true; return (IntPtr)HTTOPRIGHT; }
                if (x <= ResizeBorder && y >= h-ResizeBorder)       { handled=true; return (IntPtr)HTBOTTOMLEFT; }
                if (x >= w-ResizeBorder && y >= h-ResizeBorder)     { handled=true; return (IntPtr)HTBOTTOMRIGHT; }
                if (x <= ResizeBorder)                               { handled=true; return (IntPtr)HTLEFT; }
                if (x >= w-ResizeBorder)                             { handled=true; return (IntPtr)HTRIGHT; }
                if (y <= ResizeBorder)                               { handled=true; return (IntPtr)HTTOP; }
                if (y >= h-ResizeBorder)                             { handled=true; return (IntPtr)HTBOTTOM; }
            }
            return IntPtr.Zero;
        }
    }
}
