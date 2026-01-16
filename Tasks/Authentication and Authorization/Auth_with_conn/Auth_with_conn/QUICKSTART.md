# Quick Reference: NewUsers Table Integration

## Table Structure
```
Table Name: NewUsers
Columns:
- Id (INT) - Primary Key, Auto-increment
- Username (NVARCHAR) - User's login name
- Password (NVARCHAR) - User's password
- AccessLevel (INT) - Authorization level
```

## Access Level Mapping
- **1** = Admin (Full access to AdminPage.aspx)
- **2** = User (Access to UserPage.aspx)
- **3** = Guest (Basic access to Home.aspx only)

## Connection String Setup
Update in `Web.config`:
```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=YOUR_DATABASE_NAME;Integrated Security=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### Common Server Names:
- Local SQL Server: `localhost` or `(local)`
- SQL Express: `.\SQLEXPRESS` or `localhost\SQLEXPRESS`
- LocalDB: `(localdb)\MSSQLLocalDB`

## Verify Your Data
Run this in SSMS to check your existing data:
```sql
SELECT Id, Username, AccessLevel FROM NewUsers;
```

## Testing Login
Use existing credentials from your NewUsers table:
- Username: [from your table]
- Password: [from your table]
- AccessLevel determines where user is redirected

## Key Changes Made
1. ? Changed from `users` table to `NewUsers` table
2. ? Removed `email` column dependency
3. ? Changed from `email` field to `password` field in login
4. ? Changed `AccessLevel` from string ("Admin", "User") to integer (1, 2, 3)
5. ? Updated all authorization checks to use integer comparison
6. ? Added `GetAccessLevelName()` helper to convert integer to readable name

## Authentication Query
```sql
SELECT Id, Username, Password, AccessLevel 
FROM NewUsers 
WHERE Username = @username AND Password = @password
```

## Authorization Logic
- Admin page: Requires `AccessLevel = 1`
- User page: Requires `AccessLevel = 2`
- Home page: Any authenticated user

## Session Variables
After successful login, these are stored:
- `Session["UserId"]` - User's ID from database
- `Session["Username"]` - User's username
- `Session["AccessLevel"]` - Integer value (1, 2, or 3)

## Important Notes
?? **Security Warning**: This implementation stores passwords in plain text. For production:
1. Implement password hashing (BCrypt, PBKDF2, Argon2)
2. Use HTTPS for all communications
3. Add password complexity requirements
4. Implement account lockout after failed attempts
5. Add logging for security events
