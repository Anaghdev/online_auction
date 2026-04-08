---
description: Set up Oracle 11G (Express Edition) for the Online Auction project.
---
1. Install **Oracle Database 11G Express Edition (XE)**.
2. Open Command Prompt/SQL*Plus as SYSDBA.
3. Create the auction user:
```sql
CREATE USER auctionUser IDENTIFIED BY auctionPassword;
GRANT CONNECT, RESOURCE TO auctionUser;
```
4. Log in as `auctionUser` and create the schema:
```sql
-- Create Users Table
CREATE TABLE Users (
    UserId NUMBER PRIMARY KEY,
    FullName VARCHAR2(100),
    Username VARCHAR2(50) UNIQUE,
    Password VARCHAR2(50),
    Email VARCHAR2(100)
);

CREATE SEQUENCE users_seq START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE TRIGGER users_bir 
BEFORE INSERT ON Users FOR EACH ROW
BEGIN
  SELECT users_seq.NEXTVAL INTO :new.UserId FROM dual;
END;
/

-- Create Products Table
CREATE TABLE Products (
    ProductId NUMBER PRIMARY KEY,
    ProductName VARCHAR2(100),
    Description VARCHAR2(255),
    CurrentBid NUMBER(18,2),
    TimeRemaining VARCHAR2(50),
    Category VARCHAR2(50)
);

CREATE SEQUENCE products_seq START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE TRIGGER products_bir 
BEFORE INSERT ON Products FOR EACH ROW
BEGIN
  SELECT products_seq.NEXTVAL INTO :new.ProductId FROM dual;
END;
/

-- Create Bids Table (Schema Expansion)
CREATE TABLE Bids (
    BidId NUMBER PRIMARY KEY,
    ProductId NUMBER NOT NULL,
    UserId NUMBER NOT NULL,
    BidAmount NUMBER(18,2) NOT NULL,
    BidTime TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_bid_product FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    CONSTRAINT fk_bid_user FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE SEQUENCE bids_seq START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE TRIGGER bids_bir 
BEFORE INSERT ON Bids FOR EACH ROW
BEGIN
  SELECT bids_seq.NEXTVAL INTO :new.BidId FROM dual;
END;
/

-- Sample Data
INSERT INTO Users (FullName, Username, Password, Email) VALUES ('Administrator', 'admin', 'admin', 'admin@auction.io');

-- Seed Products
INSERT INTO Products (ProductName, Description, CurrentBid, TimeRemaining, Category) VALUES ('Vintage Rolex Daytona', 'A classic timepiece in mint condition.', 12500, '2h 45m', 'Watches');
INSERT INTO Products (ProductName, Description, CurrentBid, TimeRemaining, Category) VALUES ('1967 Shelby GT500', 'Legendary muscle car with original parts.', 85000, '5h 12m', 'Cars');
INSERT INTO Products (ProductName, Description, CurrentBid, TimeRemaining, Category) VALUES ('Bose Noise Cancelling 700', 'State-of-the-art wireless headphones.', 250, '45m', 'Tech');
INSERT INTO Products (ProductName, Description, CurrentBid, TimeRemaining, Category) VALUES ('Rare 1st Ed. Charizard', 'PSA 10 Gem Mint holographic card.', 4200, '1d 2h', 'Collectibles');

-- Seed Initial Bids
INSERT INTO Bids (ProductId, UserId, BidAmount) VALUES (1, 1, 12500);
INSERT INTO Bids (ProductId, UserId, BidAmount) VALUES (2, 1, 85000);

COMMIT;
```
6. Ensure the `web.config` connection string correctly points to `localhost:1521/XE`.
7. Download and install **Oracle Data Access Components (ODAC)** to get `Oracle.DataAccess.dll`.
8. Right-click project in Visual Studio -> **Add Reference** -> Browse -> Select `Oracle.DataAccess.dll`.
