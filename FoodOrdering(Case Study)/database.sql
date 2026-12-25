CREATE DATABASE onlinefoodordering_db;
GO
USE onlinefoodordering_db;
GO

CREATE TABLE Users (
    Uid INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    Password NVARCHAR(255),
    Mobile NVARCHAR(15)
);

CREATE TABLE Food (
    Fid INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100),
    Price DECIMAL(10,2),
    Description NVARCHAR(500),
    ImageFilename NVARCHAR(255)
);

CREATE TABLE Orders (
    Oid INT PRIMARY KEY IDENTITY,
    Uid INT FOREIGN KEY REFERENCES Users(Uid),
    TotalAmount DECIMAL(10,2),
    OrderDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE OrderDetails (
    OdId INT PRIMARY KEY IDENTITY,
    Oid INT FOREIGN KEY REFERENCES Orders(Oid),
    Fid INT FOREIGN KEY REFERENCES Food(Fid),
    Quantity INT,
    Price DECIMAL(10,2)
);
