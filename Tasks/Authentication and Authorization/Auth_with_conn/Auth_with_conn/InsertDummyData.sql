-- ========================================
-- Insert Dummy Data into NewUsers Table
-- ========================================

-- Insert Admin User (AccessLevel = 1)
INSERT INTO NewUsers (Username, Password, AccessLevel) 
VALUES ('admin', 'admin123', 1);

-- Insert Regular User (AccessLevel = 2)
INSERT INTO NewUsers (Username, Password, AccessLevel) 
VALUES ('user', 'user123', 2);

-- Verify inserted data
SELECT Id, Username, Password, AccessLevel FROM NewUsers;

-- ========================================
-- Test Credentials
-- ========================================
-- Admin Login:
--   Username: admin
--   Password: admin123
--   AccessLevel: 1 (Can access AdminPage.aspx)
--
-- User Login:
--   Username: user
--   Password: user123
--   AccessLevel: 2 (Can access UserPage.aspx)
-- ========================================
