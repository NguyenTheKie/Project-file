CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(255) NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    UserType VARCHAR(20) CHECK (UserType IN ('Manager', 'Customer', 'Shipper')) NOT NULL
);

-- Create Manager table
CREATE TABLE Manager (
    ManagerID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT,
    ManagerName VARCHAR(255) NOT NULL,
    Email VARCHAR(255),
    Phone VARCHAR(20),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- Create Customer table
CREATE TABLE Customer (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT,
    CustomerName VARCHAR(255) NOT NULL,
    Address VARCHAR(255) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- Create Shipper table
CREATE TABLE Shipper (
    ShipperID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT,
    ShipperName VARCHAR(255) NOT NULL,
    VehicleType VARCHAR(100),
    VehicleNumber VARCHAR(100),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- Create Menu table
CREATE TABLE Menu (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    ItemName VARCHAR(255) NOT NULL,
    Description TEXT,
    Price DECIMAL(10, 2) NOT NULL
);

-- Create Orders table
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT,
    ItemID INT,
    Quantity INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    OrderDate DATETIME2 DEFAULT CURRENT_TIMESTAMP,
    Status VARCHAR(20) CHECK (Status IN ('Pending', 'In Progress', 'Delivered')) NOT NULL,
    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID),
    FOREIGN KEY (ItemID) REFERENCES Menu(ItemID)
);