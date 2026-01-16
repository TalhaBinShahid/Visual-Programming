-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'UserInputDb')
BEGIN
    CREATE DATABASE UserInputDb;
END
GO

USE UserInputDb;
GO

-- Create Users Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        Address NVARCHAR(200) NOT NULL
    );
END
GO

-- Insert Sample Data (Optional)
INSERT INTO Users (Name, Email, Address) VALUES ('John Doe', 'john.doe@email.com', '123 Main St, New York');
INSERT INTO Users (Name, Email, Address) VALUES ('Jane Smith', 'jane.smith@email.com', '456 Oak Ave, Los Angeles');
INSERT INTO Users (Name, Email, Address) VALUES ('Bob Johnson', 'bob.johnson@email.com', '789 Pine Rd, Chicago');
GO
