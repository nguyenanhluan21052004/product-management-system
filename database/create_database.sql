-- ================================
-- 1. T?O DATABASE
-- ================================
CREATE DATABASE ProductManagementDB;
GO

USE ProductManagementDB;
GO

-- ================================
-- 2. B?NG CATEGORY (LO?I S?N PH?M)
-- ================================
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- ================================
-- 3. B?NG PRODUCT (S?N PH?M)
-- ================================
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Quantity INT NOT NULL,
    Description NVARCHAR(255),
    CategoryId INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Product_Category
        FOREIGN KEY (CategoryId)
        REFERENCES Categories(Id)
        ON DELETE NO ACTION
);

-- ================================
-- 4. D? LI?U M?U CATEGORY
-- ================================
INSERT INTO Categories (Name, Description) VALUES
(N'?i?n tho?i', N'Các dòng ?i?n tho?i thông minh'),
(N'Laptop', N'Laptop h?c t?p và làm vi?c'),
(N'Máy tính b?ng', N'Tablet các hãng'),
(N'Ph? ki?n', N'Ph? ki?n ?i?n t?');

-- ================================
-- 5. D? LI?U M?U PRODUCT
-- ================================
INSERT INTO Products (Name, Price, Quantity, Description, CategoryId) VALUES
(N'iPhone 15 Pro', 28990000, 10, N'Apple iPhone 15 Pro', 1),
(N'Samsung Galaxy S23', 21990000, 8, N'Samsung flagship', 1),
(N'MacBook Air M2', 28990000, 5, N'Laptop Apple M2', 2),
(N'iPad Gen 10', 11990000, 12, N'iPad th? h? 10', 3);
