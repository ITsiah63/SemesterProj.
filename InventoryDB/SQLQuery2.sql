INSERT INTO Products
    (Name, Description, Category, UnitPrice)
VALUES
    ('T-Shirt', 'Black cotton shirt', 'Clothing', 25.00),
    ('Shoes', 'Running shoes', 'Footwear', 80.00),
    ('Hoodie', 'Black hoodie', 'Clothing', 45.00);

INSERT INTO Locations
    (Name, Address, Type)
VALUES
    ('Store 1', '123 Main Street', 'Storefront'),
    ('Warehouse', '456 Industrial Road', 'Warehouse');

SELECT * FROM Products;
SELECT * FROM Locations;

INSERT INTO StockOnHand
    (ProductID, LocationID, Quantity)
VALUES
    (1, 1, 25),
    (2, 1, 10),
    (1, 2, 100),
    (3, 1, 15);


    SELECT
    p.ProductID,
    p.Name AS ProductName,
    p.Category,
    l.Name AS Location,
    p.UnitPrice,
    s.Quantity
FROM StockOnHand s
INNER JOIN Products p
    ON s.ProductID = p.ProductID
INNER JOIN Locations l
    ON s.LocationID = l.LocationID;

ALTER TABLE StockOnHand
ADD CONSTRAINT CK_StockOnHand_Quantity
CHECK (Quantity >= 0);