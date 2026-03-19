-- =============================================
-- COFFEE SHOP MANAGEMENT SYSTEM
-- MS SQL Server Database Schema
-- =============================================

CREATE DATABASE CoffeeShopDB;
GO

USE CoffeeShopDB;
GO

-- Categories Table
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- MenuItems Table
CREATE TABLE MenuItems (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    Name NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(10,2) NOT NULL,
    CostPrice DECIMAL(10,2) NOT NULL,
    ImagePath NVARCHAR(500),
    IsAvailable BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE()
);

-- Employees Table
CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(200) UNIQUE,
    Phone NVARCHAR(20),
    Role NVARCHAR(50) NOT NULL, -- Manager, Barista, Cashier, etc.
    Salary DECIMAL(10,2),
    HireDate DATE DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    Username NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Customers Table
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100),
    Email NVARCHAR(200),
    Phone NVARCHAR(20),
    LoyaltyPoints INT DEFAULT 0,
    TotalSpent DECIMAL(10,2) DEFAULT 0,
    JoinDate DATETIME DEFAULT GETDATE(),
    Notes NVARCHAR(500)
);

-- Tables Table (physical tables in the shop)
CREATE TABLE ShopTables (
    TableID INT IDENTITY(1,1) PRIMARY KEY,
    TableNumber INT NOT NULL UNIQUE,
    Capacity INT DEFAULT 4,
    Status NVARCHAR(20) DEFAULT 'Available', -- Available, Occupied, Reserved
    Location NVARCHAR(100)
);

-- Orders Table
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber NVARCHAR(20) UNIQUE,
    CustomerID INT FOREIGN KEY REFERENCES Customers(CustomerID),
    EmployeeID INT FOREIGN KEY REFERENCES Employees(EmployeeID),
    TableID INT FOREIGN KEY REFERENCES ShopTables(TableID),
    OrderType NVARCHAR(20) NOT NULL, -- DineIn, Takeaway, Delivery
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Preparing, Ready, Completed, Cancelled
    SubTotal DECIMAL(10,2) DEFAULT 0,
    DiscountAmount DECIMAL(10,2) DEFAULT 0,
    TaxAmount DECIMAL(10,2) DEFAULT 0,
    TotalAmount DECIMAL(10,2) DEFAULT 0,
    PaymentMethod NVARCHAR(50), -- Cash, Card, Digital
    PaymentStatus NVARCHAR(20) DEFAULT 'Unpaid',
    Notes NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    CompletedAt DATETIME
);

-- OrderItems Table
CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    ItemID INT FOREIGN KEY REFERENCES MenuItems(ItemID),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Customization NVARCHAR(300),
    SubTotal DECIMAL(10,2) NOT NULL
);

-- Inventory Table
CREATE TABLE Inventory (
    InventoryID INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(150) NOT NULL,
    Category NVARCHAR(100),
    Unit NVARCHAR(50), -- kg, liters, pieces
    CurrentStock DECIMAL(10,2) DEFAULT 0,
    MinStockLevel DECIMAL(10,2) DEFAULT 0,
    MaxStockLevel DECIMAL(10,2),
    CostPerUnit DECIMAL(10,2),
    Supplier NVARCHAR(200