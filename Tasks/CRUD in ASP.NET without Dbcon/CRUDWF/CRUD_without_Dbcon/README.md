# ASP.NET Web Forms CRUD Application

## Overview
This is a simple CRUD (Create, Read, Update, Delete) application built with ASP.NET Web Forms that manages user data without using a separate DbCon class. All database operations are performed directly using ADO.NET.

## Database Information
- **Database Name**: UserInputDb
- **Table Name**: Users
- **Columns**:
  - Id (INT, PRIMARY KEY, AUTO INCREMENT)
  - Name (NVARCHAR(100), NOT NULL)
  - Email (NVARCHAR(100), NOT NULL)
  - Address (NVARCHAR(200), NOT NULL)

## Setup Instructions

### 1. Create the Database
Run the SQL script located at `DatabaseScript.sql` to create the database and table:
- Open SQL Server Management Studio (SSMS) or use Visual Studio's SQL Server Object Explorer
- Connect to your LocalDB instance: `(LocalDB)\MSSQLLocalDB`
- Execute the `DatabaseScript.sql` script

Alternatively, you can run the script from Visual Studio's Package Manager Console:
```powershell
Invoke-Sqlcmd -InputFile ".\CRUD_without_Dbcon\DatabaseScript.sql" -ServerInstance "(LocalDB)\MSSQLLocalDB"
```

### 2. Verify Connection String
The connection string in `Web.config` is set to use LocalDB:
```xml
<add name="UserInputDb" connectionString="Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=UserInputDb;Integrated Security=True" providerName="System.Data.SqlClient" />
```

If you're using a different SQL Server instance, update the connection string accordingly.

### 3. Run the Application
1. Press F5 in Visual Studio to run the application
2. The application will open in your default browser
3. Navigate to Default.aspx if not already there

## Features

### Create
- Fill in the Name, Email, and Address fields
- Click the "Create" button to add a new user
- All fields are required

### Read
- All users are displayed in a GridView on page load
- The list automatically refreshes after any CRUD operation

### Update
- Click the "Edit" button next to any user in the GridView
- The form fields will be populated with the user's data
- Modify the fields as needed
- Click the "Update" button to save changes

### Delete
- Click the "Delete" button next to any user in the GridView
- A confirmation dialog will appear
- Click OK to confirm deletion

### Clear Form
- Click the "Clear" button to reset all form fields
- This will enable the Create button if Update mode was active

## Technology Stack
- **Framework**: ASP.NET Web Forms (.NET Framework 4.7.2)
- **Database**: SQL Server (LocalDB)
- **Data Access**: ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)
- **UI Components**: 
  - TextBox controls for input
  - GridView for displaying data
  - Button controls for actions
  - RequiredFieldValidator for validation

## Project Structure
```
CRUD_without_Dbcon/
??? Default.aspx              # Web form UI
??? Default.aspx.cs           # Code-behind with CRUD operations
??? Default.aspx.designer.cs  # Designer file
??? Web.config                # Configuration with connection string
??? DatabaseScript.sql        # Database creation script
??? README.md                 # This file
```

## Notes
- No separate database connection class (DbCon) is used
- Direct ADO.NET calls are made in the code-behind
- Parameterized queries are used to prevent SQL injection
- All database connections are properly disposed using `using` statements
- Form validation ensures required fields are filled
