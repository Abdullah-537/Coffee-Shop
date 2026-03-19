using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CoffeeShop.Migrations
{
    /// <inheritdoc />
    public partial class createDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryID);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LoyaltyPoints = table.Column<int>(type: "int", nullable: false),
                    TotalSpent = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalVisits = table.Column<int>(type: "int", nullable: false),
                    LoyaltyTier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastVisit = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Birthday = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Preferences = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerID);
                });

            migrationBuilder.CreateTable(
                name: "Discounts",
                columns: table => new
                {
                    DiscountID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MinOrderAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaxUses = table.Column<int>(type: "int", nullable: true),
                    UsedCount = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Discounts", x => x.DiscountID);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmployeeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmployeeID);
                });

            migrationBuilder.CreateTable(
                name: "Inventories",
                columns: table => new
                {
                    InventoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CurrentStock = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MinStockLevel = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MaxStockLevel = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    CostPerUnit = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Supplier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SupplierPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SupplierEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StorageLocation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastRestocked = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventories", x => x.InventoryID);
                });

            migrationBuilder.CreateTable(
                name: "ShopTables",
                columns: table => new
                {
                    TableID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableNumber = table.Column<int>(type: "int", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HasPowerOutlet = table.Column<bool>(type: "bit", nullable: false),
                    IsOutdoor = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopTables", x => x.TableID);
                });

            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    ItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PreparationMinutes = table.Column<int>(type: "int", nullable: false),
                    CalorieCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.ItemID);
                    table.ForeignKey(
                        name: "FK_MenuItems_Categories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "Categories",
                        principalColumn: "CategoryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    AttendanceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckOut = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HoursWorked = table.Column<decimal>(type: "decimal(4,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.AttendanceID);
                    table.ForeignKey(
                        name: "FK_Attendances_Employees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "EmployeeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expenses",
                columns: table => new
                {
                    ExpenseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Vendor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false),
                    EmployeeID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.ExpenseID);
                    table.ForeignKey(
                        name: "FK_Expenses_Employees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "EmployeeID");
                });

            migrationBuilder.CreateTable(
                name: "StockTransactions",
                columns: table => new
                {
                    TransactionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryID = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EmployeeID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTransactions", x => x.TransactionID);
                    table.ForeignKey(
                        name: "FK_StockTransactions_Employees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "EmployeeID");
                    table.ForeignKey(
                        name: "FK_StockTransactions_Inventories_InventoryID",
                        column: x => x.InventoryID,
                        principalTable: "Inventories",
                        principalColumn: "InventoryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CustomerID = table.Column<int>(type: "int", nullable: true),
                    EmployeeID = table.Column<int>(type: "int", nullable: true),
                    TableID = table.Column<int>(type: "int", nullable: true),
                    OrderType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TipAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaymentStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LoyaltyPointsEarned = table.Column<int>(type: "int", nullable: false),
                    LoyaltyPointsUsed = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DeliveryAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DeliveryStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsRefunded = table.Column<bool>(type: "bit", nullable: false),
                    RefundReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderID);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK_Orders_Employees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "Employees",
                        principalColumn: "EmployeeID");
                    table.ForeignKey(
                        name: "FK_Orders_ShopTables_TableID",
                        column: x => x.TableID,
                        principalTable: "ShopTables",
                        principalColumn: "TableID");
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    ReservationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableID = table.Column<int>(type: "int", nullable: true),
                    CustomerID = table.Column<int>(type: "int", nullable: true),
                    GuestName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    GuestPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    GuestCount = table.Column<int>(type: "int", nullable: false),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReservationTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.ReservationID);
                    table.ForeignKey(
                        name: "FK_Reservations_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK_Reservations_ShopTables_TableID",
                        column: x => x.TableID,
                        principalTable: "ShopTables",
                        principalColumn: "TableID");
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    OrderItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Customization = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SubTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.OrderItemID);
                    table.ForeignKey(
                        name: "FK_OrderItems_MenuItems_ItemID",
                        column: x => x.ItemID,
                        principalTable: "MenuItems",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderID",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "OrderID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryID", "CreatedAt", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9155), "Espresso, Latte, Cappuccino & more", true, "Hot Drinks" },
                    { 2, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9179), "Iced coffee, Cold brew & smoothies", true, "Cold Drinks" },
                    { 3, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9194), "Pastries, sandwiches & snacks", true, "Food" },
                    { 4, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9196), "Cakes, muffins & sweet treats", true, "Desserts" },
                    { 5, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9198), "Mugs, beans & accessories", true, "Merchandise" }
                });

            migrationBuilder.InsertData(
                table: "Discounts",
                columns: new[] { "DiscountID", "Code", "Description", "IsActive", "MaxUses", "MinOrderAmount", "Name", "Type", "UsedCount", "ValidFrom", "ValidTo", "Value" },
                values: new object[,]
                {
                    { 1, "HAPPY10", "10% off during happy hours", true, null, null, "Happy Hour", "Percent", 0, null, null, 10m },
                    { 2, "LOYAL5", "$5 off for loyal customers", true, null, 20m, "Loyalty Reward", "Fixed", 0, null, null, 5m },
                    { 3, "STUDENT", "15% off with valid student ID", true, null, null, "Student Discount", "Percent", 0, null, null, 15m },
                    { 4, "BDAY", "20% off on your birthday", true, null, null, "Birthday Treat", "Percent", 0, null, null, 20m }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "EmployeeID", "Address", "CreatedAt", "Email", "FirstName", "HireDate", "IsActive", "LastName", "Notes", "PasswordHash", "Phone", "Role", "Salary", "Username" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9891), "admin@brewco.com", "Admin", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Manager", null, "$2a$11$25z/y//MP4jP59h84XkWGe2LPQI5/g0cZddvnZnvUR2P91.kkJlmW", "555-0001", "Manager", 5000m, "admin" },
                    { 2, null, new DateTime(2026, 3, 19, 12, 3, 26, 741, DateTimeKind.Local).AddTicks(7583), "sara@brewco.com", "Sara", new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Barista", null, "$2a$11$1F68qh44v2TuShsrRzUYr.7cuVWJJE0jiyGptVOdPs7i.5TUvyprS", "555-0002", "Barista", 2500m, "barista" },
                    { 3, null, new DateTime(2026, 3, 19, 12, 3, 27, 3, DateTimeKind.Local).AddTicks(3465), "tom@brewco.com", "Tom", new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Cashier", null, "$2a$11$frJR.0XxT1FvOcYPT5xGMedk9mGzQvJAhfdt.DZZchRulCeVH64EW", "555-0003", "Cashier", 2200m, "cashier" }
                });

            migrationBuilder.InsertData(
                table: "Inventories",
                columns: new[] { "InventoryID", "Barcode", "Category", "CostPerUnit", "CurrentStock", "ExpiryDate", "ItemName", "LastRestocked", "MaxStockLevel", "MinStockLevel", "StorageLocation", "Supplier", "SupplierEmail", "SupplierPhone", "Unit", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, null, "Beans", 12.00m, 15m, null, "Coffee Beans (Arabica)", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3372), null, 5m, "Dry Storage", "Bean Masters", null, null, "kg", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3395) },
                    { 2, null, "Dairy", 1.20m, 20m, null, "Whole Milk", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3414), null, 8m, "Fridge", "Fresh Farms", null, null, "liters", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3415) },
                    { 3, null, "Dairy Alt", 2.50m, 8m, null, "Oat Milk", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3449), null, 4m, "Fridge", "Oatly", null, null, "liters", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3450) },
                    { 4, null, "Sweetener", 1.50m, 10m, null, "White Sugar", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3455), null, 3m, "Dry Storage", "Sugar Co", null, null, "kg", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3456) },
                    { 5, null, "Syrups", 8.00m, 4m, null, "Chocolate Syrup", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3462), null, 2m, "Shelf", "Monin", null, null, "liters", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3463) },
                    { 6, null, "Packaging", 0.08m, 500m, null, "Paper Cups (12oz)", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3469), null, 100m, "Storage Room", "Pack & Go", null, null, "pcs", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3471) },
                    { 7, null, "Bakery", 0.65m, 24m, null, "Croissant Dough", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3475), null, 10m, "Freezer", "Bakers Guild", null, null, "pcs", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3476) },
                    { 8, null, "Syrups", 9.00m, 3m, null, "Vanilla Syrup", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3481), null, 1m, "Shelf", "Monin", null, null, "liters", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3482) },
                    { 9, null, "Dairy", 5.00m, 2m, null, "Cream Cheese", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3487), null, 1m, "Fridge", "Fresh Farms", null, null, "kg", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3489) },
                    { 10, null, "Packaging", 0.05m, 600m, null, "Disposable Lids", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3493), null, 150m, "Storage Room", "Pack & Go", null, null, "pcs", new DateTime(2026, 3, 19, 12, 3, 27, 308, DateTimeKind.Local).AddTicks(3494) }
                });

            migrationBuilder.InsertData(
                table: "ShopTables",
                columns: new[] { "TableID", "Capacity", "Description", "HasPowerOutlet", "IsOutdoor", "Location", "Status", "TableNumber" },
                values: new object[,]
                {
                    { 1, 2, null, true, false, "Window", "Available", 1 },
                    { 2, 2, null, true, false, "Window", "Available", 2 },
                    { 3, 4, null, false, false, "Center", "Available", 3 },
                    { 4, 4, null, false, false, "Center", "Available", 4 },
                    { 5, 6, null, false, false, "Back", "Available", 5 },
                    { 6, 6, null, false, false, "Back", "Available", 6 },
                    { 7, 2, null, true, false, "Bar", "Available", 7 },
                    { 8, 2, null, true, false, "Bar", "Available", 8 },
                    { 9, 4, null, false, true, "Outdoor", "Available", 9 },
                    { 10, 4, null, false, true, "Outdoor", "Available", 10 }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "ItemID", "CalorieCount", "CategoryID", "CostPrice", "CreatedAt", "Description", "ImagePath", "IsAvailable", "IsFeatured", "Name", "PreparationMinutes", "Price", "Tags", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 5, 1, 0.50m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9579), null, null, true, true, "Espresso", 3, 2.50m, "Hot,Classic", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9592) },
                    { 2, 10, 1, 0.60m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9605), null, null, true, false, "Americano", 3, 3.00m, "Hot,Classic", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9606) },
                    { 3, 80, 1, 0.80m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9609), null, null, true, true, "Cappuccino", 4, 3.50m, "Hot,Popular", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9610) },
                    { 4, 120, 1, 0.90m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9613), null, null, true, true, "Latte", 4, 4.00m, "Hot,Popular", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9614) },
                    { 5, 100, 1, 0.85m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9618), null, null, true, false, "Flat White", 4, 3.75m, "Hot", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9618) },
                    { 6, 200, 1, 1.00m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9622), null, null, true, false, "Mocha", 5, 4.50m, "Hot,Sweet", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9623) },
                    { 7, 15, 1, 0.70m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9625), null, null, true, false, "Macchiato", 3, 3.25m, "Hot,Strong", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9626) },
                    { 8, 220, 1, 0.75m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9628), null, null, true, false, "Hot Chocolate", 4, 3.50m, "Hot,NonCoffee", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9629) },
                    { 9, 160, 1, 0.80m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9631), null, null, true, false, "Chai Latte", 4, 3.75m, "Hot,Tea", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9632) },
                    { 10, 130, 2, 1.00m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9635), null, null, true, true, "Iced Latte", 4, 4.50m, "Cold,Popular", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9635) },
                    { 11, 10, 2, 0.90m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9643), null, null, true, false, "Cold Brew", 2, 4.00m, "Cold,Strong", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9644) },
                    { 12, 280, 2, 1.20m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9646), null, null, true, true, "Frappuccino", 5, 5.00m, "Cold,Sweet", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9647) },
                    { 13, 10, 2, 0.70m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9650), null, null, true, false, "Iced Americano", 3, 3.50m, "Cold,Classic", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9650) },
                    { 14, 180, 2, 1.10m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9653), null, null, true, false, "Mango Smoothie", 5, 4.50m, "Cold,Vegan", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9653) },
                    { 15, 240, 3, 0.70m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9658), null, null, true, true, "Butter Croissant", 1, 2.50m, "Bakery", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9658) },
                    { 16, 320, 3, 1.60m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9661), null, null, true, false, "Avocado Toast", 7, 6.50m, "Healthy,Vegan", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9662) },
                    { 17, 450, 3, 2.00m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9664), null, null, true, false, "Club Sandwich", 8, 7.50m, "Savory", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9665) },
                    { 18, 310, 3, 1.00m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9668), null, null, true, false, "Bagel & Cream", 3, 4.50m, "Breakfast", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9668) },
                    { 19, 420, 4, 1.20m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9671), null, null, true, true, "Chocolate Cake", 2, 4.50m, "Sweet,Cake", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9671) },
                    { 20, 380, 4, 0.80m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9674), null, null, true, false, "Blueberry Muffin", 1, 3.00m, "Sweet", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9675) },
                    { 21, 480, 4, 1.40m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9677), null, null, true, false, "Cheesecake", 2, 5.00m, "Sweet,Popular", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9678) },
                    { 22, 0, 5, 3.00m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9681), null, null, true, false, "Brew & Co Mug", 0, 12.00m, "Gift", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9681) },
                    { 23, 0, 5, 5.00m, new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9684), null, null, true, false, "Coffee Beans 250g", 0, 15.00m, "Beans", new DateTime(2026, 3, 19, 12, 3, 26, 483, DateTimeKind.Local).AddTicks(9684) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_EmployeeID",
                table: "Attendances",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Discounts_Code",
                table: "Discounts",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Username",
                table: "Employees",
                column: "Username",
                unique: true,
                filter: "[Username] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_EmployeeID",
                table: "Expenses",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_CategoryID",
                table: "MenuItems",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ItemID",
                table: "OrderItems",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderID",
                table: "OrderItems",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerID",
                table: "Orders",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_EmployeeID",
                table: "Orders",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TableID",
                table: "Orders",
                column: "TableID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerID",
                table: "Reservations",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TableID",
                table: "Reservations",
                column: "TableID");

            migrationBuilder.CreateIndex(
                name: "IX_ShopTables_TableNumber",
                table: "ShopTables",
                column: "TableNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransactions_EmployeeID",
                table: "StockTransactions",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransactions_InventoryID",
                table: "StockTransactions",
                column: "InventoryID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "Discounts");

            migrationBuilder.DropTable(
                name: "Expenses");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "StockTransactions");

            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Inventories");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "ShopTables");
        }
    }
}
