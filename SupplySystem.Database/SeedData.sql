USE SupplySystemDB;

-- Добавление администратора (пароль: admin)
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, PasswordHash, Role, FullName, Email)
    VALUES ('admin', 
            '$2a$11$Xp3L7b9Q2Zq1YhY6lL8KJOV9sN3rB2C1D4E5F6G7H8I9J0K1L2M3N4O5P6Q', 
            'Admin', 
            'Администратор', 
            'admin@supply.com');
END

-- Добавление тестовых товаров
IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
    INSERT INTO Products (Name, Description, Unit, CurrentStock, MinStock, Price)
    VALUES 
    ('Молоко 1л', 'Пастеризованное молоко', 'шт', 100, 20, 80.50),
    ('Хлеб белый', 'Батон нарезной', 'шт', 50, 10, 45.00),
    ('Яйца куриные', 'С0, 10 шт', 'упак', 30, 5, 120.00);
END

-- Добавление тестовых магазинов
IF NOT EXISTS (SELECT 1 FROM Shops)
BEGIN
    INSERT INTO Shops (Name, Address, Phone, ContactPerson)
    VALUES 
    ('Продукты №1', 'ул. Ленина, 10', '+7-999-123-4567', 'Иванов И.И.'),
    ('Супермаркет "Вкусный"', 'ул. Победы, 25', '+7-999-765-4321', 'Петрова А.С.');
END