using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShop.Models
{
    // ── Category ─────────────────────────────────────────────────────────────
    public class Category
    {
        [Key] public int CategoryID { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; } = "";
        [MaxLength(255)] public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<CoffeeMenuItem> MenuItems { get; set; } = new List<CoffeeMenuItem>();
    }

    // ── CoffeeMenuItem ────────────────────────────────────────────────────────
    public class CoffeeMenuItem
    {
        [Key] public int ItemID { get; set; }
        public int CategoryID { get; set; }
        [ForeignKey(nameof(CategoryID))] public Category? Category { get; set; }
        [Required, MaxLength(150)] public string Name { get; set; } = "";
        [MaxLength(500)] public string? Description { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal Price { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal CostPrice { get; set; }
        [MaxLength(500)] public string? ImagePath { get; set; }
        public bool IsAvailable { get; set; } = true;
        public bool IsFeatured { get; set; } = false;
        [MaxLength(100)] public string? Tags { get; set; } // e.g. "Hot,Popular,Vegan"
        public int PreparationMinutes { get; set; } = 5;
        public int CalorieCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    // ── Employee ──────────────────────────────────────────────────────────────
    public class Employee
    {
        [Key] public int EmployeeID { get; set; }
        [Required, MaxLength(100)] public string FirstName { get; set; } = "";
        [Required, MaxLength(100)] public string LastName { get; set; } = "";
        [MaxLength(200)] public string? Email { get; set; }
        [MaxLength(20)]  public string? Phone { get; set; }
        [MaxLength(200)] public string? Address { get; set; }
        [Required, MaxLength(50)] public string Role { get; set; } = "Barista";
        [Column(TypeName = "decimal(10,2)")] public decimal Salary { get; set; }
        public DateTime HireDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        [MaxLength(100)] public string? Username { get; set; }
        [MaxLength(500)] public string? PasswordHash { get; set; }
        [MaxLength(500)] public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [NotMapped] public string FullName => $"{FirstName} {LastName}";
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }

    // ── Customer ──────────────────────────────────────────────────────────────
    public class Customer
    {
        [Key] public int CustomerID { get; set; }
        [Required, MaxLength(100)] public string FirstName { get; set; } = "";
        [MaxLength(100)] public string? LastName { get; set; }
        [MaxLength(200)] public string? Email { get; set; }
        [MaxLength(20)]  public string? Phone { get; set; }
        public int LoyaltyPoints { get; set; } = 0;
        [Column(TypeName = "decimal(10,2)")] public decimal TotalSpent { get; set; } = 0;
        public int TotalVisits { get; set; } = 0;
        [MaxLength(50)] public string? LoyaltyTier { get; set; } = "Bronze"; // Bronze, Silver, Gold
        public DateTime JoinDate { get; set; } = DateTime.Now;
        public DateTime? LastVisit { get; set; }
        [MaxLength(200)] public string? Address { get; set; }
        [MaxLength(20)]  public string? Birthday { get; set; } // MM-DD for birthday offers
        [MaxLength(500)] public string? Notes { get; set; }
        [MaxLength(500)] public string? Preferences { get; set; } // e.g. "No sugar, oat milk"
        [NotMapped] public string FullName => $"{FirstName} {LastName ?? ""}".Trim();
        [NotMapped] public string LoyaltyBadge => LoyaltyTier switch
        {
            "Gold"   => "🥇 Gold",
            "Silver" => "🥈 Silver",
            _        => "🥉 Bronze"
        };
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }

    // ── ShopTable ─────────────────────────────────────────────────────────────
    public class ShopTable
    {
        [Key] public int TableID { get; set; }
        public int TableNumber { get; set; }
        public int Capacity { get; set; } = 4;
        [MaxLength(20)] public string Status { get; set; } = "Available";
        [MaxLength(100)] public string? Location { get; set; }
        [MaxLength(100)] public string? Description { get; set; }
        public bool HasPowerOutlet { get; set; } = false;
        public bool IsOutdoor { get; set; } = false;
        [NotMapped] public string StatusEmoji => Status switch
        {
            "Occupied" => "🔴",
            "Reserved" => "🟡",
            _ => "🟢"
        };
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }

    // ── Order ─────────────────────────────────────────────────────────────────
    public class Order
    {
        [Key] public int OrderID { get; set; }
        [MaxLength(20)] public string OrderNumber { get; set; } = "";
        public int? CustomerID { get; set; }
        [ForeignKey(nameof(CustomerID))] public Customer? Customer { get; set; }
        public int? EmployeeID { get; set; }
        [ForeignKey(nameof(EmployeeID))] public Employee? Employee { get; set; }
        public int? TableID { get; set; }
        [ForeignKey(nameof(TableID))] public ShopTable? Table { get; set; }
        [Required, MaxLength(20)] public string OrderType { get; set; } = "DineIn";
        [MaxLength(20)] public string Status { get; set; } = "Pending";
        [Column(TypeName = "decimal(10,2)")] public decimal SubTotal { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal DiscountAmount { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal DiscountPercent { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal TaxAmount { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal TipAmount { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal TotalAmount { get; set; }
        [MaxLength(50)] public string? PaymentMethod { get; set; }
        [MaxLength(20)] public string PaymentStatus { get; set; } = "Unpaid";
        public int LoyaltyPointsEarned { get; set; } = 0;
        public int LoyaltyPointsUsed { get; set; } = 0;
        [MaxLength(500)] public string? Notes { get; set; }
        [MaxLength(200)] public string? DeliveryAddress { get; set; }
        [MaxLength(20)] public string? DeliveryStatus { get; set; }
        public bool IsRefunded { get; set; } = false;
        [MaxLength(500)] public string? RefundReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    // ── OrderItem ─────────────────────────────────────────────────────────────
    public class OrderItem
    {
        [Key] public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        [ForeignKey(nameof(OrderID))] public Order? Order { get; set; }
        public int ItemID { get; set; }
        [ForeignKey(nameof(ItemID))] public CoffeeMenuItem? CoffeeMenuItem { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal UnitPrice { get; set; }
        [MaxLength(300)] public string? Customization { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal SubTotal { get; set; }
    }

    // ── Inventory ─────────────────────────────────────────────────────────────
    public class Inventory
    {
        [Key] public int InventoryID { get; set; }
        [Required, MaxLength(150)] public string ItemName { get; set; } = "";
        [MaxLength(100)] public string? Category { get; set; }
        [MaxLength(50)]  public string? Unit { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal CurrentStock { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal MinStockLevel { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal? MaxStockLevel { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal? CostPerUnit { get; set; }
        [MaxLength(200)] public string? Supplier { get; set; }
        [MaxLength(20)]  public string? SupplierPhone { get; set; }
        [MaxLength(200)] public string? SupplierEmail { get; set; }
        [MaxLength(50)]  public string? StorageLocation { get; set; }
        [MaxLength(50)]  public string? Barcode { get; set; }
        public DateTime LastRestocked { get; set; } = DateTime.Now;
        public DateTime? ExpiryDate { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        [NotMapped] public bool IsLowStock => CurrentStock <= MinStockLevel;
        [NotMapped] public bool IsExpiringSoon =>
            ExpiryDate.HasValue && ExpiryDate.Value <= DateTime.Today.AddDays(7);
    }

    // ── Expense ───────────────────────────────────────────────────────────────
    public class Expense
    {
        [Key] public int ExpenseID { get; set; }
        [Required, MaxLength(200)] public string Title { get; set; } = "";
        [MaxLength(100)] public string? Category { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        [MaxLength(500)] public string? Notes { get; set; }
        [MaxLength(200)] public string? ReceiptNumber { get; set; }
        [MaxLength(200)] public string? Vendor { get; set; }
        public bool IsRecurring { get; set; } = false;
        public int? EmployeeID { get; set; }
        [ForeignKey(nameof(EmployeeID))] public Employee? Employee { get; set; }
    }

    // ── Reservation (NEW) ─────────────────────────────────────────────────────
    public class Reservation
    {
        [Key] public int ReservationID { get; set; }
        public int? TableID { get; set; }
        [ForeignKey(nameof(TableID))] public ShopTable? Table { get; set; }
        public int? CustomerID { get; set; }
        [ForeignKey(nameof(CustomerID))] public Customer? Customer { get; set; }
        [Required, MaxLength(150)] public string GuestName { get; set; } = "";
        [MaxLength(20)] public string? GuestPhone { get; set; }
        public int GuestCount { get; set; } = 2;
        public DateTime ReservationDate { get; set; }
        public TimeSpan ReservationTime { get; set; }
        public int DurationMinutes { get; set; } = 90;
        [MaxLength(20)] public string Status { get; set; } = "Confirmed"; // Confirmed, Seated, Completed, Cancelled, NoShow
        [MaxLength(500)] public string? SpecialRequests { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [NotMapped] public string DisplayTime =>
            $"{ReservationDate:dd MMM} {DateTime.Today.Add(ReservationTime):hh:mm tt}";
    }

    // ── Attendance (NEW) ──────────────────────────────────────────────────────
    public class Attendance
    {
        [Key] public int AttendanceID { get; set; }
        public int EmployeeID { get; set; }
        [ForeignKey(nameof(EmployeeID))] public Employee? Employee { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        [MaxLength(20)] public string Status { get; set; } = "Present"; // Present, Absent, Late, HalfDay
        [MaxLength(500)] public string? Notes { get; set; }
        [Column(TypeName = "decimal(4,2)")] public decimal? HoursWorked { get; set; }
        [NotMapped] public string Duration =>
            CheckIn.HasValue && CheckOut.HasValue
                ? $"{(CheckOut.Value - CheckIn.Value).TotalHours:F1}h"
                : CheckIn.HasValue ? "On shift" : "-";
    }

    // ── StockTransaction (NEW) ────────────────────────────────────────────────
    public class StockTransaction
    {
        [Key] public int TransactionID { get; set; }
        public int InventoryID { get; set; }
        [ForeignKey(nameof(InventoryID))] public Inventory? Inventory { get; set; }
        [MaxLength(20)] public string Type { get; set; } = "In"; // In, Out, Adjustment, Waste
        [Column(TypeName = "decimal(10,2)")] public decimal Quantity { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal? UnitCost { get; set; }
        [MaxLength(500)] public string? Reason { get; set; }
        public int? EmployeeID { get; set; }
        [ForeignKey(nameof(EmployeeID))] public Employee? Employee { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    // ── Discount/Promo (NEW) ──────────────────────────────────────────────────
    public class Discount
    {
        [Key] public int DiscountID { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; } = "";
        [MaxLength(50)] public string Code { get; set; } = "";
        [MaxLength(20)] public string Type { get; set; } = "Percent"; // Percent, Fixed, BOGO
        [Column(TypeName = "decimal(10,2)")] public decimal Value { get; set; }
        [Column(TypeName = "decimal(10,2)")] public decimal? MinOrderAmount { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public int? MaxUses { get; set; }
        public int UsedCount { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        [MaxLength(300)] public string? Description { get; set; }
        [NotMapped] public bool IsValid =>
            IsActive &&
            (ValidFrom == null || ValidFrom <= DateTime.Now) &&
            (ValidTo   == null || ValidTo   >= DateTime.Now) &&
            (MaxUses   == null || UsedCount < MaxUses);
    }
}
