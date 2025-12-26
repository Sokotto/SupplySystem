CREATE DATABASE SupplySystemDB;
GO

USE SupplySystemDB;
GO

-- Пользователи системы
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Email NVARCHAR(100),
    Role NVARCHAR(20) NOT NULL DEFAULT 'User',
    FullName NVARCHAR(100),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    IsActive BIT NOT NULL DEFAULT 1
);

-- Товары
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500),
    Unit NVARCHAR(20) NOT NULL,
    CurrentStock DECIMAL(10,2) NOT NULL DEFAULT 0,
    MinStock DECIMAL(10,2) NOT NULL DEFAULT 0,
    Price DECIMAL(10,2) NOT NULL,
    CreatedBy INT FOREIGN KEY REFERENCES Users(Id),
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Магазины
CREATE TABLE Shops (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Address NVARCHAR(300) NOT NULL,
    Phone NVARCHAR(20),
    ContactPerson NVARCHAR(100),
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Заказы магазинов
CREATE TABLE Orders (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ShopId INT NOT NULL FOREIGN KEY REFERENCES Shops(Id),
    OrderDate DATE NOT NULL DEFAULT GETDATE(),
    Month DATE NOT NULL, -- Месяц поставки
    Status NVARCHAR(20) NOT NULL DEFAULT 'Новая',
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy INT FOREIGN KEY REFERENCES Users(Id)
);

-- Позиции заказа
CREATE TABLE OrderItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT NOT NULL FOREIGN KEY REFERENCES Orders(Id),
    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(Id),
    Quantity DECIMAL(10,2) NOT NULL,
    FulfilledQuantity DECIMAL(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT CHK_Quantity CHECK (Quantity > 0)
);

-- Накладные
CREATE TABLE Invoices (
    Id INT PRIMARY KEY IDENTITY(1,1),
    InvoiceNumber NVARCHAR(50) NOT NULL UNIQUE,
    ShopId INT NOT NULL FOREIGN KEY REFERENCES Shops(Id),
    OrderId INT FOREIGN KEY REFERENCES Orders(Id),
    InvoiceDate DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Создана',
    CreatedBy INT FOREIGN KEY REFERENCES Users(Id)
);

-- Позиции накладной
CREATE TABLE InvoiceItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    InvoiceId INT NOT NULL FOREIGN KEY REFERENCES Invoices(Id),
    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(Id),
    Quantity DECIMAL(10,2) NOT NULL,
    CONSTRAINT CHK_InvoiceQuantity CHECK (Quantity > 0)
);

-- Приход товаров (допоставки)
CREATE TABLE Supplies (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SupplyDate DATETIME NOT NULL DEFAULT GETDATE(),
    Supplier NVARCHAR(200) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Ожидается',
    CreatedBy INT FOREIGN KEY REFERENCES Users(Id)
);

-- Позиции прихода
CREATE TABLE SupplyItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SupplyId INT NOT NULL FOREIGN KEY REFERENCES Supplies(Id),
    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(Id),
    Quantity DECIMAL(10,2) NOT NULL,
    CONSTRAINT CHK_SupplyQuantity CHECK (Quantity > 0)
);

-- Индексы для оптимизации
CREATE INDEX IX_Orders_ShopId ON Orders(ShopId);
CREATE INDEX IX_Orders_Month ON Orders(Month);
CREATE INDEX IX_Orders_Status ON Orders(Status);
CREATE INDEX IX_OrderItems_OrderId ON OrderItems(OrderId);
CREATE INDEX IX_InvoiceItems_InvoiceId ON InvoiceItems(InvoiceId);
CREATE INDEX IX_Users_Username ON Users(Username);
GO

-- Триггер для обновления остатков товаров при отгрузке
CREATE TRIGGER UpdateStockOnInvoice
ON InvoiceItems
AFTER INSERT
AS
BEGIN
    UPDATE Products
    SET CurrentStock = CurrentStock - i.Quantity
    FROM Products p
    INNER JOIN inserted i ON p.Id = i.ProductId
END
GO

-- Триггер для обновления остатков при приходе товара
CREATE TRIGGER UpdateStockOnSupply
ON SupplyItems
AFTER INSERT
AS
BEGIN
    UPDATE Products
    SET CurrentStock = CurrentStock + i.Quantity
    FROM Products p
    INNER JOIN inserted i ON p.Id = i.ProductId
END
GO

-- Вставка тестовых данных
INSERT INTO Users (Username, PasswordHash, Role, FullName, Email)
VALUES 
('admin', '$2a$11$Xp3L7b9Q2Zq1YhY6lL8KJOV9sN3rB2C1D4E5F6G7H8I9J0K1L2M3N4O5P6Q', 'Admin', 'Администратор системы', 'admin@supply.com'),
('manager', '$2a$11$A1B2C3D4E5F6G7H8I9J0K1L2M3N4O5P6Q7R8S9T0U1V2W3X4Y5Z6a7b8c', 'Manager', 'Менеджер склада', 'manager@supply.com');
GO
