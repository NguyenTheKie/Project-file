insert into dbo.Users values ('huyvu', '168', 'manager'),('kiet', '123', 'customer'),('bachdz', '456', 'shipper')
select * from dbo.Menu 
CREATE TABLE Orders2 (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    Username varchar(50),
    ItemID INT,
    Quantity INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    
    FOREIGN KEY (ItemID) REFERENCES Menu(ItemID)
);
select * from dbo.Orders2 
select Orders2.ItemID, Orders2.OrderID, Menu.ItemName, Menu.Price from Orders2, Menu
where Orders2.ItemID = Menu.ItemID and Orders2.ItemID = 2

CREATE TABLE Orders3 (
    OrderID INT PRIMARY KEY,
    Username varchar(50),
    ItemID INT,
    Quantity INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    
    FOREIGN KEY (ItemID) REFERENCES Menu(ItemID)
);
select * from Orders3