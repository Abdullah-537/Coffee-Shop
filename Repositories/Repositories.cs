using CoffeeShop.Data;
using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoffeeShop.Repositories
{
    // ── NEW DbContext per operation to avoid concurrency issues ──────────────

    public class Repository<T> where T : class
    {
        protected CoffeeShopDbContext NewDb() => new CoffeeShopDbContext();

        public async Task<List<T>> GetAllAsync()
        {
            using var db = NewDb();
            return await db.Set<T>().ToListAsync();
        }
        public async Task<T?> GetByIdAsync(int id)
        {
            using var db = NewDb();
            return await db.Set<T>().FindAsync(id);
        }
        public async Task AddAsync(T entity)
        {
            using var db = NewDb();
            await db.Set<T>().AddAsync(entity);
            await db.SaveChangesAsync();
        }
        public async Task UpdateAsync(T entity)
        {
            using var db = NewDb();
            db.Set<T>().Update(entity);
            await db.SaveChangesAsync();
        }
        public async Task DeleteAsync(T entity)
        {
            using var db = NewDb();
            db.Set<T>().Remove(entity);
            await db.SaveChangesAsync();
        }
    }

    public class CategoryRepository : Repository<Category>
    {
        public async Task<List<Category>> GetActiveAsync()
        {
            using var db = NewDb();
            return await db.Categories.Where(c => c.IsActive).ToListAsync();
        }
    }

    public class MenuItemRepository : Repository<CoffeeMenuItem>
    {
        public async Task<List<CoffeeMenuItem>> GetAllWithCategoryAsync()
        {
            using var db = NewDb();
            return await db.MenuItems.Include(m => m.Category).AsNoTracking().ToListAsync();
        }
        public new async Task AddAsync(CoffeeMenuItem entity)
        {
            using var db = NewDb();
            entity.Category = null;
            await db.MenuItems.AddAsync(entity);
            await db.SaveChangesAsync();
        }
        public new async Task UpdateAsync(CoffeeMenuItem entity)
        {
            using var db = NewDb();
            entity.Category = null;
            db.MenuItems.Update(entity);
            await db.SaveChangesAsync();
        }
    }

    public class EmployeeRepository : Repository<Employee>
    {
        public async Task<Employee?> LoginAsync(string username, string password)
        {
            using var db = NewDb();
            var emp = await db.Employees.FirstOrDefaultAsync(
                e => e.Username == username && e.IsActive);
            if (emp == null) return null;
            return BCrypt.Net.BCrypt.Verify(password, emp.PasswordHash) ? emp : null;
        }
        public async Task<List<Employee>> GetActiveAsync()
        {
            using var db = NewDb();
            return await db.Employees.Where(e => e.IsActive).ToListAsync();
        }
    }

    public class CustomerRepository : Repository<Customer>
    {
        public async Task<List<Customer>> SearchAsync(string term)
        {
            using var db = NewDb();
            return await db.Customers.Where(c =>
                c.FirstName.Contains(term) ||
                (c.Phone != null && c.Phone.Contains(term)) ||
                (c.Email != null && c.Email.Contains(term))).ToListAsync();
        }
    }

    // ── TABLE REPOSITORY — with status management ────────────────────────────
    public class TableRepository : Repository<ShopTable>
    {
        public async Task<List<ShopTable>> GetAvailableAsync()
        {
            using var db = NewDb();
            return await db.ShopTables.Where(t => t.Status == "Available").ToListAsync();
        }

        /// <summary>Set a table to Occupied when an order is placed on it.</summary>
        public async Task SetOccupiedAsync(int tableId)
        {
            using var db = NewDb();
            var table = await db.ShopTables.FindAsync(tableId);
            if (table == null) return;
            table.Status = "Occupied";
            await db.SaveChangesAsync();
        }

        /// <summary>Set a table back to Available when order is paid/completed.</summary>
        public async Task SetAvailableAsync(int tableId)
        {
            using var db = NewDb();
            var table = await db.ShopTables.FindAsync(tableId);
            if (table == null) return;
            table.Status = "Available";
            await db.SaveChangesAsync();
        }
    }

    // ── ORDER REPOSITORY ─────────────────────────────────────────────────────
    public class OrderRepository : Repository<Order>
    {
        private readonly TableRepository _tableRepo = new();

        public async Task<List<Order>> GetTodaysOrdersAsync()
        {
            using var db = NewDb();
            return await db.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.Table)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.CoffeeMenuItem)
                .Where(o => o.CreatedAt.Date == DateTime.Today)
                .OrderByDescending(o => o.CreatedAt)
                .AsNoTracking().ToListAsync();
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            using var db = NewDb();
            return await db.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.Table)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.CoffeeMenuItem)
                .OrderByDescending(o => o.CreatedAt)
                .AsNoTracking().ToListAsync();
        }

        public async Task<List<Order>> GetActiveOrdersAsync()
        {
            using var db = NewDb();
            return await db.Orders
                .Include(o => o.Customer)
                .Include(o => o.Table)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.CoffeeMenuItem)
                .Where(o => o.Status == "Pending" || o.Status == "Preparing" || o.Status == "Ready")
                .OrderBy(o => o.CreatedAt)
                .AsNoTracking().ToListAsync();
        }

        public async Task<List<Order>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            using var db = NewDb();
            return await db.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.CoffeeMenuItem)
                .Where(o => o.CreatedAt.Date >= from.Date && o.CreatedAt.Date <= to.Date)
                .OrderByDescending(o => o.CreatedAt)
                .AsNoTracking().ToListAsync();
        }

        /// <summary>Place a new order and mark its table as Occupied.</summary>
        public new async Task AddAsync(Order order)
        {
            using var db = NewDb();
            foreach (var oi in order.OrderItems)
            { oi.CoffeeMenuItem = null; oi.Order = null; }
            order.Customer = null;
            order.Employee = null;
            order.Table    = null;

            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();

            // Mark table occupied
            if (order.TableID.HasValue)
                await _tableRepo.SetOccupiedAsync(order.TableID.Value);
        }

        /// <summary>Update order status/payment. Frees table when paid.</summary>
        public new async Task UpdateAsync(Order order)
        {
            using var db = NewDb();
            var existing = await db.Orders.FindAsync(order.OrderID);
            if (existing == null) return;

            var oldTableId     = existing.TableID;
            existing.Status        = order.Status;
            existing.PaymentStatus = order.PaymentStatus;
            existing.PaymentMethod = order.PaymentMethod;
            existing.CompletedAt   = order.CompletedAt;
            existing.Notes         = order.Notes;
            existing.TableID       = order.TableID;
            await db.SaveChangesAsync();

            // Free the table if order is completed/paid
            if (order.Status == "Completed" || order.PaymentStatus == "Paid")
            {
                var tableId = order.TableID ?? oldTableId;
                if (tableId.HasValue)
                    await _tableRepo.SetAvailableAsync(tableId.Value);
            }
        }

        /// <summary>Mark order as Paid + Completed in one call.</summary>
        public async Task MarkPaidAsync(int orderId, string paymentMethod = "Cash")
        {
            using var db = NewDb();
            var order = await db.Orders.FindAsync(orderId);
            if (order == null) return;
            var tableId = order.TableID;
            order.Status        = "Completed";
            order.PaymentStatus = "Paid";
            order.PaymentMethod = paymentMethod;
            order.CompletedAt   = DateTime.Now;
            await db.SaveChangesAsync();

            if (tableId.HasValue)
                await _tableRepo.SetAvailableAsync(tableId.Value);
        }

        /// <summary>Update only the status field (Pending → Preparing → Ready → Completed).</summary>
        public async Task UpdateStatusAsync(int orderId, string status)
        {
            using var db = NewDb();
            var order = await db.Orders.FindAsync(orderId);
            if (order == null) return;
            var tableId = order.TableID;
            order.Status = status;
            if (status == "Completed") order.CompletedAt = DateTime.Now;
            await db.SaveChangesAsync();

            if (status == "Completed" && tableId.HasValue)
                await _tableRepo.SetAvailableAsync(tableId.Value);
        }

        public string GenerateOrderNumber() =>
            $"ORD-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";

        public async Task<decimal> GetTodaysRevenueAsync()
        {
            using var db = NewDb();
            return await db.Orders
                .Where(o => o.CreatedAt.Date == DateTime.Today && o.PaymentStatus == "Paid")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;
        }

        public async Task<int> GetTodaysOrderCountAsync()
        {
            using var db = NewDb();
            return await db.Orders.CountAsync(o => o.CreatedAt.Date == DateTime.Today);
        }
    }

    public class InventoryRepository : Repository<Inventory>
    {
        public async Task<List<Inventory>> GetLowStockAsync()
        {
            using var db = NewDb();
            return await db.Inventories
                .Where(i => i.CurrentStock <= i.MinStockLevel).ToListAsync();
        }
    }

    public class ExpenseRepository : Repository<Expense>
    {
        public async Task<List<Expense>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            using var db = NewDb();
            return await db.Expenses
                .Include(e => e.Employee)
                .Where(e => e.Date.Date >= from.Date && e.Date.Date <= to.Date)
                .OrderByDescending(e => e.Date)
                .AsNoTracking().ToListAsync();
        }
        public async Task<decimal> GetMonthlyTotalAsync()
        {
            using var db = NewDb();
            return await db.Expenses
                .Where(e => e.Date.Month == DateTime.Now.Month &&
                            e.Date.Year  == DateTime.Now.Year)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;
        }
    }
}
