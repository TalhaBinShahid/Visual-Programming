# ASP.NET Web Forms Authentication and Authorization System

This project demonstrates authentication and authorization in ASP.NET Web Forms using a **connection-oriented approach** (ADO.NET with SqlConnection, SqlCommand, SqlDataReader, etc.).

## Features

- **Authentication**: User login using username and password
- **Authorization**: Role-based access control using integer access levels (1=Admin, 2=User, 3=Guest)
- **Connection-Oriented ADO.NET**: Uses SqlConnection, SqlCommand, SqlDataReader for database operations
- **Forms Authentication**: Secure session management
- **Protected Pages**: Different pages for different access levels

## Database Setup

### Existing Table Structure

The application uses the **NewUsers** table in SSMS with the following structure:

```sql
CREATE TABLE NewUsers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    AccessLevel INT NOT NULL
);
```

### Access Level Values

- **1** = Admin (Full administrative privileges)
- **2** = User (Standard user access)
- **3** = Guest (Limited access)

### Configure Connection String

Edit `Web.config` and update the connection string to point to your SQL Server:

```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Data Source=YOUR_SERVER;Initial Catalog=YOUR_DATABASE;Integrated Security=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Replace:
- `YOUR_SERVER` with your SQL Server instance name (e.g., `localhost`, `.\SQLEXPRESS`, or `(localdb)\MSSQLLocalDB`)
- `YOUR_DATABASE` with your database name where NewUsers table exists

## Project Structure

### Core Files

1. **DatabaseHelper.cs**
   - Connection-oriented database operations
   - `AuthenticateUser()` - Validates username and password
   - `GetAllUsers()` - Retrieves all users (Admin only)
   - `CheckAccess()` - Verifies user access level (integer)
   - `GetAccessLevelName()` - Converts integer access level to readable name

2. **Web.config**
   - Connection string configuration
   - Forms authentication settings
   - Authorization rules

3. **Global.asax / Global.asax.cs**
   - Application-level event handling
   - Session management
   - Authorization checks on each request using integer access levels

### Pages

1. **Login.aspx**
   - User authentication page
   - Validates username and password against NewUsers table
   - Redirects to appropriate page based on AccessLevel (1=Admin, 2=User)

2. **Home.aspx**
   - Default landing page for authenticated users
   - Displays username and access level
   - Shows navigation links based on access level

3. **AdminPage.aspx**
   - Admin-only page (AccessLevel = 1)
   - Displays all users in a GridView
   - Shows "Access Denied" for non-admin users

4. **UserPage.aspx**
   - User-level page (AccessLevel = 2)
   - Displays user profile information
   - Shows "Access Denied" for non-user access levels

## How It Works

### Authentication Flow

1. User enters username and password on Login page
2. `DatabaseHelper.AuthenticateUser()` queries NewUsers table using SqlConnection and SqlCommand
3. If valid, user data (Id, Username, AccessLevel) is stored in Session variables
4. Forms authentication cookie is created
5. User is redirected based on their AccessLevel (1=Admin, 2=User)

### Authorization Flow

1. `Global.asax` intercepts all requests via `Application_BeginRequest`
2. Checks if user is authenticated
3. Validates Session variables exist
4. Enforces page-level authorization using integer AccessLevel:
   - AdminPage.aspx requires AccessLevel = 1 (Admin)
   - UserPage.aspx requires AccessLevel = 2 (User)
5. Redirects to appropriate page if access is denied

### Connection-Oriented Approach

The `DatabaseHelper` class demonstrates connection-oriented ADO.NET:

```csharp
// SqlConnection - manages database connection
using (SqlConnection conn = new SqlConnection(connectionString))
{
    // SqlCommand - executes SQL queries
    using (SqlCommand cmd = new SqlCommand(query, conn))
    {
        cmd.Parameters.AddWithValue("@username", username);
        cmd.Parameters.AddWithValue("@password", password);
        
        conn.Open();
        
        // SqlDataReader - reads data row by row
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            if (reader.Read())
            {
                // Convert integer AccessLevel
                int accessLevel = Convert.ToInt32(reader["AccessLevel"]);
            }
        }
    }
}
```

## Testing the Application

### Sample Test Accounts

The application uses your existing NewUsers table. Use the usernames and passwords from your database.

Example format (you'll need to check your actual data):

| Username | Password | AccessLevel | Role  |
|----------|----------|-------------|-------|
| admin    | (yours)  | 1           | Admin |
| john     | (yours)  | 2           | User  |

### Testing Steps

1. Ensure your NewUsers table has data with AccessLevel values (1 for Admin, 2 for User)
2. Update Web.config with your SQL Server connection string
3. Run the application
4. You'll be redirected to Login.aspx
5. Enter username and password from your NewUsers table
6. Test different scenarios:
   - Login as admin (AccessLevel=1) ? should access AdminPage
   - Login as user (AccessLevel=2) ? should access UserPage
   - Try accessing AdminPage as user ? should show Access Denied
   - Try accessing UserPage as admin ? should show Access Denied

## Security Features

1. **Forms Authentication**: Secure cookie-based authentication
2. **Session Management**: User data stored in server-side sessions
3. **Authorization Checks**: Global application-level checks using integer access levels
4. **SQL Parameterization**: Prevents SQL injection attacks
5. **Connection Pooling**: Efficient database connection management
6. **Deny Anonymous Access**: All pages except Login require authentication

?? **WARNING**: This implementation stores passwords in plain text, which is **NOT SECURE** for production use. For production applications, implement proper password hashing (BCrypt, PBKDF2, or Argon2).

## Key Concepts Demonstrated

### Connection-Oriented ADO.NET
- SqlConnection for database connections
- SqlCommand for executing queries
- SqlDataReader for forward-only data reading
- SqlDataAdapter for filling DataTables
- Proper resource disposal using `using` statements

### Forms Authentication
- Authentication mode configuration
- Login URL and default URL
- Timeout settings
- SetAuthCookie for session management

### Authorization
- Role-based access control using integer values
- Page-level authorization
- Dynamic content display based on roles
- Access denied handling

## Database Table Structure

Your existing **NewUsers** table should have:
- `Id` (INT) - Primary key, identity column
- `Username` (NVARCHAR) - User's login name
- `Password` (NVARCHAR) - User's password (plain text - not recommended for production)
- `AccessLevel` (INT) - Authorization level (1=Admin, 2=User, 3=Guest)

## Troubleshooting

### Common Issues

1. **Connection String Error**
   - Verify server name and database name in Web.config
   - Check SQL Server authentication settings
   - Test connection using SQL Server Management Studio (SSMS)
   - Ensure the NewUsers table exists in the specified database

2. **Login Failed**
   - Verify NewUsers table exists with correct columns
   - Check that you have actual data in NewUsers table
   - Confirm username and password match database records exactly
   - Check AccessLevel values are integers (1, 2, or 3)

3. **Access Denied**
   - Confirm user's AccessLevel in database (1=Admin, 2=User)
   - Check Session variables are set correctly
   - Verify Global.asax authorization logic
   - Ensure AccessLevel is stored as integer, not string

4. **Build Errors**
   - Ensure all .designer.cs files are present
   - Check that all controls in ASPX match designer declarations
   - Verify System.Web references are added

## License

This is a demonstration project for educational purposes.
