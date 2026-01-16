# Database Migration Guide

## Creating and Applying Migrations

### Step 1: Open Package Manager Console

In Visual Studio:
1. Go to **Tools** ? **NuGet Package Manager** ? **Package Manager Console**
2. Make sure the Default project is set to **LibraryManagementSystem**
Update
### Step 2: Create Initial Migration

Run the following command in Package Manager Console:

```powershell
Add-Migration InitialCreate
```

This will create a new migration file in the `Migrations` folder with:
- Database schema for Books, Members, and IssueRecords tables
- Seed data for sample books and members

### Step 3: Apply Migration to Database

Run the following command:

```powershell
Update-Database
```

This will:
- Create the database (LibraryManagementDb)
- Create all tables with relationships
- Insert seed data

### Alternative: Using .NET CLI

If you prefer using command line:

```bash
# Create migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update
```

### Step 4: Verify Database Creation

1. Open **SQL Server Object Explorer** in Visual Studio
2. Navigate to **(localdb)\mssqllocaldb** ? **Databases**
3. You should see **LibraryManagementDb**
4. Expand it to see Tables:
   - Books
   - Members
   - IssueRecords
   - __EFMigrationsHistory

### Step 5: Run the Application

Press **F5** or click **Start** to run the application.

## Troubleshooting

### Error: "A network-related or instance-specific error"

**Solution**: Make sure SQL Server LocalDB is installed and running.

To check if LocalDB is installed:
```bash
sqllocaldb info
```

To start LocalDB:
```bash
sqllocaldb start mssqllocaldb
```

### Error: "Build failed"

**Solution**: Clean and rebuild the solution
1. In Visual Studio: **Build** ? **Clean Solution**
2. Then: **Build** ? **Rebuild Solution**

### Error: "Unable to create an object of type 'LibraryDbContext'"

**Solution**: Make sure you're in the correct directory and the connection string is valid.

### Recreating Database

If you need to recreate the database from scratch:

```powershell
# Drop the database
Drop-Database

# Remove all migrations
Remove-Migration

# Create new migration
Add-Migration InitialCreate

# Apply migration
Update-Database
```

## Common Commands

```powershell
# View all migrations
Get-Migration

# Revert to a specific migration
Update-Database -Migration MigrationName

# Generate SQL script for migrations
Script-Migration

# Remove last migration (if not applied)
Remove-Migration
```

## Database Connection String Options

### LocalDB (Default)
```json
"Server=(localdb)\\mssqllocaldb;Database=LibraryManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### SQL Server Express
```json
"Server=.\\SQLEXPRESS;Database=LibraryManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### SQL Server with Username/Password
```json
"Server=YOUR_SERVER;Database=LibraryManagementDb;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

## After First Run

Once the database is created and the application is running successfully:

1. Navigate to **Home** page - You'll see the dashboard with statistics
2. Click **Books** - Add some books to the library
3. Click **Members** - Register some members
4. Click **Issue/Return** - Issue books to members and test the return functionality

## Next Steps

1. ? Create database using migrations
2. ? Run the application
3. ? Test CRUD operations for Books
4. ? Test CRUD operations for Members
5. ? Test Issue/Return functionality
6. ? Test fine calculation for overdue books
7. ? Test search and filter features

Congratulations! Your Library Management System is ready to use! ??
