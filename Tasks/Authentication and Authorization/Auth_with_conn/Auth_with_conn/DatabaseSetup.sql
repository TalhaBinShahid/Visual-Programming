-- ========================================
-- Database Documentation
-- ASP.NET Authentication System
-- ========================================

-- EXISTING TABLE: NewUsers
-- This script documents the existing table structure
-- The table should already exist in your SSMS database

-- Expected Table Structure:
-- CREATE TABLE NewUsers (
--     Id INT PRIMARY KEY IDENTITY(1,1),
--     Username NVARCHAR(50) NOT NULL,
--     Password NVARCHAR(255) NOT NULL,
--     AccessLevel INT NOT NULL
-- );

-- ========================================
-- Access Level Values
-- ========================================
-- 1 = Admin (Full administrative access)
-- 2 = User (Standard user access)
-- 3 = Guest (Limited access)

-- ========================================
-- Sample Data (if needed)
-- ========================================
-- Uncomment and run these INSERT statements if you need to add test users

-- INSERT INTO NewUsers (Username, Password, AccessLevel) VALUES 
-- ('admin', 'admin123', 1),
-- ('superadmin', 'super123', 1),
-- ('john', 'john123', 2),
-- ('jane', 'jane123', 2),
-- ('bob', 'bob123', 2),
-- ('guest', 'guest123', 3);

-- ========================================
-- Verify Your Data
-- ========================================
SELECT * FROM NewUsers;

-- ========================================
-- Query Examples Used by Application
-- ========================================

-- Authentication Query (DatabaseHelper.AuthenticateUser)
-- SELECT Id, Username, Password, AccessLevel 
-- FROM NewUsers 
-- WHERE Username = @username AND Password = @password;

-- Get All Users (DatabaseHelper.GetAllUsers - Admin only)
-- SELECT Id, Username, AccessLevel FROM NewUsers;

-- Check Access Level (DatabaseHelper.CheckAccess)
-- SELECT AccessLevel FROM NewUsers WHERE Username = @username;

-- ========================================
-- IMPORTANT NOTES
-- ========================================
-- 1. Update Web.config connection string to point to your SQL Server instance
-- 2. This implementation stores passwords in plain text (NOT SECURE for production)
-- 3. For production, implement password hashing (e.g., BCrypt, PBKDF2)
-- 4. Ensure your database is configured correctly in SSMS
-- 5. Test with existing users in your NewUsers table
