CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL
);

CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    Category VARCHAR(100) NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    CHECK (UnitPrice > 0)
);

CREATE TABLE Locations (
    LocationID INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    Address VARCHAR(255) NOT NULL,
    Type VARCHAR(50) NOT NULL
);

CREATE TABLE StockOnHand (
    ProductID INT NOT NULL,
    LocationID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,

    PRIMARY KEY (ProductID, LocationID),

    FOREIGN KEY (ProductID)
        REFERENCES Products(ProductID),

    FOREIGN KEY (LocationID)
        REFERENCES Locations(LocationID),

    CHECK (Quantity >= 0)
);