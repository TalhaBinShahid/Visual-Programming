using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Models
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<IssueRecord> IssueRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<IssueRecord>()
                .HasOne(ir => ir.Book)
                .WithMany(b => b.IssueRecords)
                .HasForeignKey(ir => ir.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IssueRecord>()
                .HasOne(ir => ir.Member)
                .WithMany(m => m.IssueRecords)
                .HasForeignKey(ir => ir.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial data (optional)
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 1,
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    ISBN = "978-0743273565",
                    Publisher = "Scribner",
                    PublicationYear = 1925,
                    TotalCopies = 5,
                    AvailableCopies = 5,
                    Description = "A classic American novel",
                    DateAdded = new DateTime(2024, 1, 1)
                },
                new Book
                {
                    BookId = 2,
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    ISBN = "978-0061120084",
                    Publisher = "Harper Perennial",
                    PublicationYear = 1960,
                    TotalCopies = 3,
                    AvailableCopies = 3,
                    Description = "A gripping tale of racial injustice",
                    DateAdded = new DateTime(2024, 1, 1)
                }
            );

            modelBuilder.Entity<Member>().HasData(
                new Member
                {
                    MemberId = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@example.com",
                    PhoneNumber = "123-456-7890",
                    Address = "123 Main St, City, State",
                    MembershipDate = new DateTime(2024, 1, 1),
                    IsActive = true
                }
            );
        }
    }
}
