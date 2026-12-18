CREATE TABLE Orders2 (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    Username varchar(50),
    ItemID INT,
    Quantity INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    
    FOREIGN KEY (ItemID) REFERENCES Menu(ItemID)
);