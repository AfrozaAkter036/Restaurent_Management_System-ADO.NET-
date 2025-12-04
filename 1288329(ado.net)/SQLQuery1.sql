DROP DATABASE RestaurantDB
GO
CREATE DATABASE RestaurantDB
GO

USE RestaurantDB
GO

CREATE TABLE restaurantInfo
(
    Id INT NOT NULL PRIMARY KEY,
    restaurantName VARCHAR(50) NOT NULL
)
GO

CREATE TABLE foodCategory
(
    categoryId INT PRIMARY KEY NOT NULL,
    categoryName VARCHAR(50) NOT NULL
)
GO

CREATE TABLE Position
(
    PositionId INT PRIMARY KEY NOT NULL,
    PositionName NVARCHAR(50) NOT NULL
)
GO
INSERT INTO Position VALUES (1, 'Chef')
INSERT INTO Position VALUES (2, 'Waiter')
INSERT INTO Position VALUES (3, 'Manager')
INSERT INTO Position VALUES (4, 'Cashier')
INSERT INTO Position VALUES (5, 'Cleaner')

CREATE TABLE menuItem
(
    itemId INT PRIMARY KEY NOT NULL,
    itemName VARCHAR(50) NOT NULL,
    Id INT REFERENCES restaurantInfo(Id),
    categoryId INT REFERENCES foodCategory(categoryId),
    itemImage VARBINARY(MAX),
    Price MONEY NOT NULL
)
GO

CREATE TABLE foodSupplier
(
    id INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    itemId INT REFERENCES menuItem(itemId),
    supplierName VARCHAR(50) NOT NULL,
    PositionId INT REFERENCES Position(PositionId)	
)
GO


