using CommunityToolkit.Mvvm.ComponentModel;
using CoffeeShop.Helpers;
using CoffeeShop.Models;
using CoffeeShop.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace CoffeeShop.ViewModels
{
    // ── Dashboard ────────────────────────────────────────────────────────────
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly OrderRepository     _orderRepo = new();
        private readonly InventoryRepository _invRepo   = new();
        private readonly CustomerRepository  _custRepo  = new();

        [ObservableProperty] private decimal todayRevenue;
        [ObservableProperty] private int todayOrders;
        [ObservableProperty] private int lowStockCount;
        [ObservableProperty] private int totalCustomers;
        [ObservableProperty] private string greeting = "";
        [ObservableProperty] private ObservableCollection<Order> activeOrders = new();

        public DashboardViewModel()
        {
            Greeting = $"Good {GetTimeOfDay()}, {AppSession.CurrentUser?.FirstName}!";
        }

        private static string GetTimeOfDay() => DateTime.Now.Hour switch
        {
            < 12 => "Morning", < 17 => "Afternoon", _ => "Evening"
        };

        public async Task LoadAsync()
        {
            TodayRevenue   = await _orderRepo.GetTodaysRevenueAsync();
            TodayOrders    = await _orderRepo.GetTodaysOrderCountAsync();
            LowStockCount  = (await _invRepo.GetLowStockAsync()).Count;
            TotalCustomers = (await _custRepo.GetAllAsync()).Count;
            ActiveOrders   = new ObservableCollection<Order>(
                await _orderRepo.GetActiveOrdersAsync());
        }
    }

    // ── Order ────────────────────────────────────────────────────────────────
    public partial class OrderViewModel : ObservableObject
    {
        private readonly OrderRepository    _orderRepo = new();
        private readonly MenuItemRepository _menuRepo  = new();
        private readonly CustomerRepository _custRepo  = new();
        private readonly TableRepository    _tableRepo = new();

        [ObservableProperty] private ObservableCollection<CoffeeMenuItem> menuItems    = new();
        [ObservableProperty] private ObservableCollection<OrderItem>      currentCart  = new();
        [ObservableProperty] private ObservableCollection<Order>          allOrders    = new();
        [ObservableProperty] private ObservableCollection<ShopTable>      tables       = new();
        [ObservableProperty] private ObservableCollection<Customer>       customers    = new();
        [ObservableProperty] private decimal    cartTotal;
        [ObservableProperty] private string     selectedOrderType = "DineIn";
        [ObservableProperty] private ShopTable? selectedTable;
        [ObservableProperty] private Customer?  selectedCustomer;

        public async Task LoadAsync()
        {
            MenuItems  = new ObservableCollection<CoffeeMenuItem>(
                await _menuRepo.GetAllWithCategoryAsync());
            AllOrders  = new ObservableCollection<Order>(
                await _orderRepo.GetAllOrdersAsync());
            Tables     = new ObservableCollection<ShopTable>(
                await _tableRepo.GetAllAsync());
            Customers  = new ObservableCollection<Customer>(
                await _custRepo.GetAllAsync());
        }

        public void AddToCart(CoffeeMenuItem item)
        {
            for (int i = 0; i < CurrentCart.Count; i++)
            {
                if (CurrentCart[i].ItemID == item.ItemID)
                {
                    var idx = i;
                    var ex  = CurrentCart[idx];
                    CurrentCart.RemoveAt(idx);
                    ex.Quantity++;
                    ex.SubTotal = ex.Quantity * ex.UnitPrice;
                    CurrentCart.Insert(idx, ex);
                    RecalcTotal();
                    return;
                }
            }
            CurrentCart.Add(new OrderItem
            {
                ItemID = item.ItemID, CoffeeMenuItem = item,
                Quantity = 1, UnitPrice = item.Price, SubTotal = item.Price
            });
            RecalcTotal();
        }

        public void RemoveFromCart(OrderItem item)
        {
            CurrentCart.Remove(item);
            RecalcTotal();
        }

        private void RecalcTotal()
        {
            decimal t = 0;
            foreach (var ci in CurrentCart) t += ci.SubTotal;
            CartTotal = t;
        }

        public async Task<bool> PlaceOrderAsync()
        {
            if (CurrentCart.Count == 0) return false;
            var tax   = CartTotal * 0.05m;
            var items = new System.Collections.Generic.List<OrderItem>();
            foreach (var ci in CurrentCart)
                items.Add(new OrderItem
                {
                    ItemID = ci.ItemID, Quantity = ci.Quantity,
                    UnitPrice = ci.UnitPrice, SubTotal = ci.SubTotal,
                    Customization = ci.Customization
                });

            var order = new Order
            {
                OrderNumber   = _orderRepo.GenerateOrderNumber(),
                EmployeeID    = AppSession.CurrentUser?.EmployeeID,
                CustomerID    = SelectedCustomer?.CustomerID,
                TableID       = SelectedTable?.TableID,
                OrderType     = SelectedOrderType,
                Status        = "Pending",
                SubTotal      = CartTotal,
                TaxAmount     = tax,
                TotalAmount   = CartTotal + tax,
                PaymentStatus = "Unpaid",
                CreatedAt     = DateTime.Now,
                OrderItems    = items
            };
            await _orderRepo.AddAsync(order);  // auto marks table Occupied
            CurrentCart.Clear();
            CartTotal = 0;
            await LoadAsync();
            return true;
        }

        public async Task MarkPaidAsync(Order order, string method = "Cash")
        {
            await _orderRepo.MarkPaidAsync(order.OrderID, method);
            await LoadAsync();
        }

        public async Task UpdateStatusAsync(Order order, string status)
        {
            await _orderRepo.UpdateStatusAsync(order.OrderID, status);
            await LoadAsync();
        }
    }

    // ── Menu ─────────────────────────────────────────────────────────────────
    public partial class MenuViewModel : ObservableObject
    {
        private readonly MenuItemRepository _menuRepo = new();
        private readonly CategoryRepository _catRepo  = new();

        [ObservableProperty] private ObservableCollection<CoffeeMenuItem> menuItems  = new();
        [ObservableProperty] private ObservableCollection<Category>       categories = new();

        public async Task LoadAsync()
        {
            MenuItems  = new ObservableCollection<CoffeeMenuItem>(
                await _menuRepo.GetAllWithCategoryAsync());
            Categories = new ObservableCollection<Category>(
                await _catRepo.GetAllAsync());
        }

        public async Task SaveItemAsync(CoffeeMenuItem item)
        {
            item.UpdatedAt = DateTime.Now;
            if (item.ItemID == 0) await _menuRepo.AddAsync(item);
            else await _menuRepo.UpdateAsync(item);
            await LoadAsync();
        }

        public async Task DeleteItemAsync(CoffeeMenuItem item)
        {
            await _menuRepo.DeleteAsync(item);
            await LoadAsync();
        }
    }

    // ── Employee ─────────────────────────────────────────────────────────────
    public partial class EmployeeViewModel : ObservableObject
    {
        private readonly EmployeeRepository _repo = new();
        [ObservableProperty] private ObservableCollection<Employee> employees = new();

        public async Task LoadAsync()
        {
            Employees = new ObservableCollection<Employee>(await _repo.GetAllAsync());
        }

        public async Task SaveAsync(Employee emp)
        {
            if (!string.IsNullOrWhiteSpace(emp.PasswordHash) &&
                !emp.PasswordHash.StartsWith("$2"))
                emp.PasswordHash = BCrypt.Net.BCrypt.HashPassword(emp.PasswordHash);
            if (emp.EmployeeID == 0) await _repo.AddAsync(emp);
            else await _repo.UpdateAsync(emp);
            await LoadAsync();
        }

        public async Task DeleteAsync(Employee emp)
        {
            emp.IsActive = false;
            await _repo.UpdateAsync(emp);
            await LoadAsync();
        }
    }

    // ── Customer ─────────────────────────────────────────────────────────────
    public partial class CustomerViewModel : ObservableObject
    {
        private readonly CustomerRepository _repo = new();
        [ObservableProperty] private ObservableCollection<Customer> customers = new();

        public async Task LoadAsync()
        {
            Customers = new ObservableCollection<Customer>(await _repo.GetAllAsync());
        }

        public async Task SaveAsync(Customer c)
        {
            if (c.CustomerID == 0) await _repo.AddAsync(c);
            else await _repo.UpdateAsync(c);
            await LoadAsync();
        }

        public async Task DeleteAsync(Customer c)
        {
            await _repo.DeleteAsync(c);
            await LoadAsync();
        }
    }

    // ── Inventory ─────────────────────────────────────────────────────────────
    public partial class InventoryViewModel : ObservableObject
    {
        private readonly InventoryRepository _repo = new();
        [ObservableProperty] private ObservableCollection<Inventory> items         = new();
        [ObservableProperty] private ObservableCollection<Inventory> lowStockItems = new();

        public async Task LoadAsync()
        {
            Items         = new ObservableCollection<Inventory>(await _repo.GetAllAsync());
            LowStockItems = new ObservableCollection<Inventory>(await _repo.GetLowStockAsync());
        }

        public async Task SaveAsync(Inventory inv)
        {
            inv.UpdatedAt = DateTime.Now;
            if (inv.InventoryID == 0) await _repo.AddAsync(inv);
            else await _repo.UpdateAsync(inv);
            await LoadAsync();
        }

        public async Task DeleteAsync(Inventory inv)
        {
            await _repo.DeleteAsync(inv);
            await LoadAsync();
        }
    }

    // ── Reports ──────────────────────────────────────────────────────────────
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly OrderRepository   _orderRepo = new();
        private readonly ExpenseRepository _expRepo   = new();

        [ObservableProperty] private DateTime fromDate = DateTime.Today.AddDays(-7);
        [ObservableProperty] private DateTime toDate   = DateTime.Today;
        [ObservableProperty] private decimal  totalRevenue;
        [ObservableProperty] private decimal  totalExpenses;
        [ObservableProperty] private decimal  netProfit;
        [ObservableProperty] private int      totalOrders;
        [ObservableProperty] private ObservableCollection<Order>   orders   = new();
        [ObservableProperty] private ObservableCollection<Expense> expenses = new();

        public async Task LoadAsync()
        {
            var ords = await _orderRepo.GetByDateRangeAsync(FromDate, ToDate);
            var exps = await _expRepo.GetByDateRangeAsync(FromDate, ToDate);
            Orders   = new ObservableCollection<Order>(ords);
            Expenses = new ObservableCollection<Expense>(exps);
            decimal rev = 0, exp = 0;
            foreach (var o in ords) if (o.PaymentStatus == "Paid") rev += o.TotalAmount;
            foreach (var e in exps) exp += e.Amount;
            TotalRevenue = rev; TotalExpenses = exp;
            TotalOrders  = ords.Count; NetProfit = rev - exp;
        }
    }
}
