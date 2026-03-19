using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Data
{
    public class CoffeeShopDbContext : DbContext
    {
        public DbSet<Category>         Categories       { get; set; }
        public DbSet<CoffeeMenuItem>   MenuItems        { get; set; }
        public DbSet<Employee>         Employees        { get; set; }
        public DbSet<Customer>         Customers        { get; set; }
        public DbSet<ShopTable>        ShopTables       { get; set; }
        public DbSet<Order>            Orders           { get; set; }
        public DbSet<OrderItem>        OrderItems       { get; set; }
        public DbSet<Inventory>        Inventories      { get; set; }
        public DbSet<Expense>          Expenses         { get; set; }
        public DbSet<Reservation>      Reservations     { get; set; }
        public DbSet<Attendance>       Attendances      { get; set; }
        public DbSet<StockTransaction> StockTransactions{ get; set; }
        public DbSet<Discount>         Discounts        { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder o) =>
            o.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=CoffeeShopDB;Trusted_Connection=True;TrustServerCertificate=True;");

        protected override void OnModelCreating(ModelBuilder m)
        {
            base.OnModelCreating(m);

            m.Entity<ShopTable>().HasIndex(t => t.TableNumber).IsUnique();
            m.Entity<Employee>().HasIndex(e => e.Username).IsUnique();
            m.Entity<Order>().HasIndex(o => o.OrderNumber).IsUnique();
            m.Entity<Discount>().HasIndex(d => d.Code).IsUnique();

            // ── Seed Categories ──
            m.Entity<Category>().HasData(
                new Category { CategoryID=1, Name="Hot Drinks",   Description="Espresso, Latte, Cappuccino & more" },
                new Category { CategoryID=2, Name="Cold Drinks",  Description="Iced coffee, Cold brew & smoothies" },
                new Category { CategoryID=3, Name="Food",         Description="Pastries, sandwiches & snacks" },
                new Category { CategoryID=4, Name="Desserts",     Description="Cakes, muffins & sweet treats" },
                new Category { CategoryID=5, Name="Merchandise",  Description="Mugs, beans & accessories" }
            );

            // ── Seed Menu Items ──
            m.Entity<CoffeeMenuItem>().HasData(
                new CoffeeMenuItem { ItemID=1,  CategoryID=1, Name="Espresso",         Price=2.50m, CostPrice=0.50m, IsFeatured=true,  Tags="Hot,Classic",    PreparationMinutes=3,  CalorieCount=5 },
                new CoffeeMenuItem { ItemID=2,  CategoryID=1, Name="Americano",        Price=3.00m, CostPrice=0.60m,                   Tags="Hot,Classic",    PreparationMinutes=3,  CalorieCount=10 },
                new CoffeeMenuItem { ItemID=3,  CategoryID=1, Name="Cappuccino",       Price=3.50m, CostPrice=0.80m, IsFeatured=true,  Tags="Hot,Popular",    PreparationMinutes=4,  CalorieCount=80 },
                new CoffeeMenuItem { ItemID=4,  CategoryID=1, Name="Latte",            Price=4.00m, CostPrice=0.90m, IsFeatured=true,  Tags="Hot,Popular",    PreparationMinutes=4,  CalorieCount=120 },
                new CoffeeMenuItem { ItemID=5,  CategoryID=1, Name="Flat White",       Price=3.75m, CostPrice=0.85m,                   Tags="Hot",            PreparationMinutes=4,  CalorieCount=100 },
                new CoffeeMenuItem { ItemID=6,  CategoryID=1, Name="Mocha",            Price=4.50m, CostPrice=1.00m,                   Tags="Hot,Sweet",      PreparationMinutes=5,  CalorieCount=200 },
                new CoffeeMenuItem { ItemID=7,  CategoryID=1, Name="Macchiato",        Price=3.25m, CostPrice=0.70m,                   Tags="Hot,Strong",     PreparationMinutes=3,  CalorieCount=15 },
                new CoffeeMenuItem { ItemID=8,  CategoryID=1, Name="Hot Chocolate",    Price=3.50m, CostPrice=0.75m,                   Tags="Hot,NonCoffee",  PreparationMinutes=4,  CalorieCount=220 },
                new CoffeeMenuItem { ItemID=9,  CategoryID=1, Name="Chai Latte",       Price=3.75m, CostPrice=0.80m,                   Tags="Hot,Tea",        PreparationMinutes=4,  CalorieCount=160 },
                new CoffeeMenuItem { ItemID=10, CategoryID=2, Name="Iced Latte",       Price=4.50m, CostPrice=1.00m, IsFeatured=true,  Tags="Cold,Popular",   PreparationMinutes=4,  CalorieCount=130 },
                new CoffeeMenuItem { ItemID=11, CategoryID=2, Name="Cold Brew",        Price=4.00m, CostPrice=0.90m,                   Tags="Cold,Strong",    PreparationMinutes=2,  CalorieCount=10 },
                new CoffeeMenuItem { ItemID=12, CategoryID=2, Name="Frappuccino",      Price=5.00m, CostPrice=1.20m, IsFeatured=true,  Tags="Cold,Sweet",     PreparationMinutes=5,  CalorieCount=280 },
                new CoffeeMenuItem { ItemID=13, CategoryID=2, Name="Iced Americano",   Price=3.50m, CostPrice=0.70m,                   Tags="Cold,Classic",   PreparationMinutes=3,  CalorieCount=10 },
                new CoffeeMenuItem { ItemID=14, CategoryID=2, Name="Mango Smoothie",   Price=4.50m, CostPrice=1.10m,                   Tags="Cold,Vegan",     PreparationMinutes=5,  CalorieCount=180 },
                new CoffeeMenuItem { ItemID=15, CategoryID=3, Name="Butter Croissant", Price=2.50m, CostPrice=0.70m, IsFeatured=true,  Tags="Bakery",         PreparationMinutes=1,  CalorieCount=240 },
                new CoffeeMenuItem { ItemID=16, CategoryID=3, Name="Avocado Toast",    Price=6.50m, CostPrice=1.60m,                   Tags="Healthy,Vegan",  PreparationMinutes=7,  CalorieCount=320 },
                new CoffeeMenuItem { ItemID=17, CategoryID=3, Name="Club Sandwich",    Price=7.50m, CostPrice=2.00m,                   Tags="Savory",         PreparationMinutes=8,  CalorieCount=450 },
                new CoffeeMenuItem { ItemID=18, CategoryID=3, Name="Bagel & Cream",    Price=4.50m, CostPrice=1.00m,                   Tags="Breakfast",      PreparationMinutes=3,  CalorieCount=310 },
                new CoffeeMenuItem { ItemID=19, CategoryID=4, Name="Chocolate Cake",   Price=4.50m, CostPrice=1.20m, IsFeatured=true,  Tags="Sweet,Cake",     PreparationMinutes=2,  CalorieCount=420 },
                new CoffeeMenuItem { ItemID=20, CategoryID=4, Name="Blueberry Muffin", Price=3.00m, CostPrice=0.80m,                   Tags="Sweet",          PreparationMinutes=1,  CalorieCount=380 },
                new CoffeeMenuItem { ItemID=21, CategoryID=4, Name="Cheesecake",       Price=5.00m, CostPrice=1.40m,                   Tags="Sweet,Popular",  PreparationMinutes=2,  CalorieCount=480 },
                new CoffeeMenuItem { ItemID=22, CategoryID=5, Name="Brew & Co Mug",    Price=12.00m,CostPrice=3.00m,                   Tags="Gift",           PreparationMinutes=0,  CalorieCount=0 },
                new CoffeeMenuItem { ItemID=23, CategoryID=5, Name="Coffee Beans 250g",Price=15.00m,CostPrice=5.00m,                   Tags="Beans",          PreparationMinutes=0,  CalorieCount=0 }
            );

            // ── Seed Tables ──
            m.Entity<ShopTable>().HasData(
                new ShopTable { TableID=1,  TableNumber=1,  Capacity=2, Location="Window",  HasPowerOutlet=true,  IsOutdoor=false },
                new ShopTable { TableID=2,  TableNumber=2,  Capacity=2, Location="Window",  HasPowerOutlet=true,  IsOutdoor=false },
                new ShopTable { TableID=3,  TableNumber=3,  Capacity=4, Location="Center",  HasPowerOutlet=false, IsOutdoor=false },
                new ShopTable { TableID=4,  TableNumber=4,  Capacity=4, Location="Center",  HasPowerOutlet=false, IsOutdoor=false },
                new ShopTable { TableID=5,  TableNumber=5,  Capacity=6, Location="Back",    HasPowerOutlet=false, IsOutdoor=false },
                new ShopTable { TableID=6,  TableNumber=6,  Capacity=6, Location="Back",    HasPowerOutlet=false, IsOutdoor=false },
                new ShopTable { TableID=7,  TableNumber=7,  Capacity=2, Location="Bar",     HasPowerOutlet=true,  IsOutdoor=false },
                new ShopTable { TableID=8,  TableNumber=8,  Capacity=2, Location="Bar",     HasPowerOutlet=true,  IsOutdoor=false },
                new ShopTable { TableID=9,  TableNumber=9,  Capacity=4, Location="Outdoor", HasPowerOutlet=false, IsOutdoor=true  },
                new ShopTable { TableID=10, TableNumber=10, Capacity=4, Location="Outdoor", HasPowerOutlet=false, IsOutdoor=true  }
            );

            // ── Seed Employees ──
            m.Entity<Employee>().HasData(
                new Employee
                {
                    EmployeeID=1, FirstName="Admin", LastName="Manager",
                    Email="admin@brewco.com", Phone="555-0001",
                    Role="Manager", Salary=5000,
                    Username="admin",
                    PasswordHash=BCrypt.Net.BCrypt.HashPassword("admin123"),
                    HireDate=new System.DateTime(2023,1,1)
                },
                new Employee
                {
                    EmployeeID=2, FirstName="Sara", LastName="Barista",
                    Email="sara@brewco.com", Phone="555-0002",
                    Role="Barista", Salary=2500,
                    Username="barista",
                    PasswordHash=BCrypt.Net.BCrypt.HashPassword("barista123"),
                    HireDate=new System.DateTime(2023,3,15)
                },
                new Employee
                {
                    EmployeeID=3, FirstName="Tom", LastName="Cashier",
                    Email="tom@brewco.com", Phone="555-0003",
                    Role="Cashier", Salary=2200,
                    Username="cashier",
                    PasswordHash=BCrypt.Net.BCrypt.HashPassword("cashier123"),
                    HireDate=new System.DateTime(2023,6,1)
                }
            );

            // ── Seed Inventory ──
            m.Entity<Inventory>().HasData(
                new Inventory { InventoryID=1,  ItemName="Coffee Beans (Arabica)",  Category="Beans",      Unit="kg",    CurrentStock=15,  MinStockLevel=5,  CostPerUnit=12.00m,  Supplier="Bean Masters",   StorageLocation="Dry Storage" },
                new Inventory { InventoryID=2,  ItemName="Whole Milk",             Category="Dairy",      Unit="liters",CurrentStock=20,  MinStockLevel=8,  CostPerUnit=1.20m,   Supplier="Fresh Farms",    StorageLocation="Fridge" },
                new Inventory { InventoryID=3,  ItemName="Oat Milk",               Category="Dairy Alt",  Unit="liters",CurrentStock=8,   MinStockLevel=4,  CostPerUnit=2.50m,   Supplier="Oatly",          StorageLocation="Fridge" },
                new Inventory { InventoryID=4,  ItemName="White Sugar",            Category="Sweetener",  Unit="kg",    CurrentStock=10,  MinStockLevel=3,  CostPerUnit=1.50m,   Supplier="Sugar Co",       StorageLocation="Dry Storage" },
                new Inventory { InventoryID=5,  ItemName="Chocolate Syrup",        Category="Syrups",     Unit="liters",CurrentStock=4,   MinStockLevel=2,  CostPerUnit=8.00m,   Supplier="Monin",          StorageLocation="Shelf" },
                new Inventory { InventoryID=6,  ItemName="Paper Cups (12oz)",      Category="Packaging",  Unit="pcs",   CurrentStock=500, MinStockLevel=100,CostPerUnit=0.08m,   Supplier="Pack & Go",      StorageLocation="Storage Room" },
                new Inventory { InventoryID=7,  ItemName="Croissant Dough",        Category="Bakery",     Unit="pcs",   CurrentStock=24,  MinStockLevel=10, CostPerUnit=0.65m,   Supplier="Bakers Guild",   StorageLocation="Freezer" },
                new Inventory { InventoryID=8,  ItemName="Vanilla Syrup",          Category="Syrups",     Unit="liters",CurrentStock=3,   MinStockLevel=1,  CostPerUnit=9.00m,   Supplier="Monin",          StorageLocation="Shelf" },
                new Inventory { InventoryID=9,  ItemName="Cream Cheese",           Category="Dairy",      Unit="kg",    CurrentStock=2,   MinStockLevel=1,  CostPerUnit=5.00m,   Supplier="Fresh Farms",    StorageLocation="Fridge" },
                new Inventory { InventoryID=10, ItemName="Disposable Lids",        Category="Packaging",  Unit="pcs",   CurrentStock=600, MinStockLevel=150,CostPerUnit=0.05m,   Supplier="Pack & Go",      StorageLocation="Storage Room" }
            );

            // ── Seed Discounts ──
            m.Entity<Discount>().HasData(
                new Discount { DiscountID=1, Name="Happy Hour",       Code="HAPPY10", Type="Percent", Value=10, Description="10% off during happy hours",         IsActive=true },
                new Discount { DiscountID=2, Name="Loyalty Reward",   Code="LOYAL5",  Type="Fixed",   Value=5,  Description="$5 off for loyal customers",          IsActive=true, MinOrderAmount=20 },
                new Discount { DiscountID=3, Name="Student Discount", Code="STUDENT", Type="Percent", Value=15, Description="15% off with valid student ID",        IsActive=true },
                new Discount { DiscountID=4, Name="Birthday Treat",   Code="BDAY",    Type="Percent", Value=20, Description="20% off on your birthday",             IsActive=true }
            );
        }
    }
}
