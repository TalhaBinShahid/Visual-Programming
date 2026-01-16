# Library Management System

A comprehensive Library Management System built with ASP.NET Core MVC using Entity Framework Core (Code-First approach).

## Features

### 1. Book Management
- Add, edit, view, and delete books
- Track book availability (total and available copies)
- Search and sort books by title, author, or ISBN
- View issue history for each book
- Data validation using data annotations

### 2. Member Management
- Register and manage library members
- Track member status (Active/Inactive)
- Search members by name, email, or phone
- View member's borrowing history
- Complete contact information management

### 3. Issue/Return Management
- Issue books to members
- Return books with automatic fine calculation
- Track due dates and overdue books
- Automatic inventory management (available copies)
- 14-day loan period
- $5 per day fine for overdue books
- Filter records by status (Issued, Returned, Overdue)

## Technical Stack

- **Framework**: ASP.NET Core MVC (.NET 10)
- **Database**: SQL Server
- **ORM**: Entity Framework Core 10.0.1
- **Frontend**: Bootstrap 5, Bootstrap Icons
- **Architecture**: MVC Pattern with Code-First Approach

## Project Structure

```
LibraryManagementSystem/
??? Models/
?   ??? Book.cs                 # Book entity with validations
?   ??? Member.cs               # Member entity with validations
?   ??? IssueRecord.cs          # Issue/Return record entity
?   ??? LibraryDbContext.cs     # Database context
??? Controllers/
?   ??? HomeController.cs       # Dashboard controller
?   ??? BooksController.cs      # Book management controller
?   ??? MembersController.cs    # Member management controller
?   ??? IssueRecordsController.cs # Issue/Return controller
??? Views/
    ??? Home/
    ??? Books/
    ??? Members/
    ??? IssueRecords/
```

## Setup Instructions

### Prerequisites
- Visual Studio 2022 or later
- .NET 10 SDK
- SQL Server (LocalDB or full version)

### Database Setup

1. **Update Connection String** (if needed)
   
   Open `appsettings.json` and modify the connection string:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```

2. **Create Database using Migrations**

   Open Package Manager Console in Visual Studio and run:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

   Or using .NET CLI:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

### Running the Application

1. Build the solution:
   ```bash
   dotnet build
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. Open your browser and navigate to: `https://localhost:5001` (or the port shown in console)

## Data Models

### Book Model
- **BookId**: Primary key
- **Title**: Book title (required, max 200 chars)
- **Author**: Author name (required, max 100 chars)
- **ISBN**: ISBN number (required, 10-13 chars)
- **Publisher**: Publisher name (required, max 100 chars)
- **PublicationYear**: Year of publication (1900-2100)
- **TotalCopies**: Total number of copies (0-1000)
- **AvailableCopies**: Currently available copies (0-1000)
- **Description**: Book description (optional, max 500 chars)
- **DateAdded**: Date when book was added

### Member Model
- **MemberId**: Primary key
- **FirstName**: First name (required, max 50 chars)
- **LastName**: Last name (required, max 50 chars)
- **Email**: Email address (required, valid email format)
- **PhoneNumber**: Phone number (required, valid phone format)
- **Address**: Physical address (required, max 200 chars)
- **MembershipDate**: Date of membership
- **IsActive**: Active status flag

### IssueRecord Model
- **IssueRecordId**: Primary key
- **BookId**: Foreign key to Book
- **MemberId**: Foreign key to Member
- **IssueDate**: Date when book was issued
- **DueDate**: Date when book should be returned
- **ReturnDate**: Actual return date (nullable)
- **Status**: Current status (Issued/Returned/Overdue)
- **FineAmount**: Fine amount for overdue books
- **Notes**: Additional notes (optional)

## Key Features Implementation

### 1. Data Validation
All models use Data Annotations for validation:
- Required fields
- String length constraints
- Range validations
- Email and phone format validation
- Regular expressions for ISBN

### 2. CRUD Operations
Complete CRUD operations implemented for:
- Books (Create, Read, Update, Delete)
- Members (Create, Read, Update, Delete)
- Issue Records (Create, Read, Update, Delete)

### 3. Business Logic
- **Book Issuing**: 
  - Checks book availability
  - Decreases available copies
  - Sets 14-day due date
  - Only shows available books and active members

- **Book Returning**:
  - Calculates fine for overdue books ($5/day)
  - Increases available copies
  - Updates return date and status
  - Displays fine amount if applicable

### 4. Search and Filter
- **Books**: Search by title, author, or ISBN; Sort by title or author
- **Members**: Search by name, email, or phone; Filter by active status
- **Issue Records**: Filter by status (Issued, Returned, Overdue)

### 5. Dashboard
Home page displays:
- Total number of books
- Total number of members
- Currently issued books
- Overdue books count

## Database Relationships

- **Book** ? **IssueRecord**: One-to-Many (One book can have multiple issue records)
- **Member** ? **IssueRecord**: One-to-Many (One member can have multiple issue records)
- Delete behavior set to Restrict to prevent accidental data loss

## Seed Data

The application includes initial seed data:
- 2 sample books
- 1 sample member

You can modify or remove seed data in `LibraryDbContext.cs` ? `OnModelCreating` method.

## Future Enhancements

Potential features to add:
- User authentication and authorization
- Book categories and genres
- Book reservations
- Email notifications for due dates
- Reports and analytics
- Fine payment tracking
- Barcode scanning for books
- Export data to Excel/PDF

## Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database exists (run migrations)

### Migration Issues
- Delete Migrations folder and recreate:
  ```powershell
  Remove-Migration
  Add-Migration InitialCreate
  Update-Database
  ```

### Build Errors
- Clean and rebuild solution:
  ```bash
  dotnet clean
  dotnet build
  ```

## License

This project is for educational purposes.

## Support

For issues or questions, please refer to the ASP.NET Core documentation:
- https://docs.microsoft.com/aspnet/core
- https://docs.microsoft.com/ef/core
