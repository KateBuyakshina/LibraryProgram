using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace LibraryProgram
{
    public partial class MyDatabaseContext : DbContext
    {
        public MyDatabaseContext()
            : base("name=MyDatabaseContext")
        {
        }

        public virtual DbSet<Authors> Authors { get; set; }
        public virtual DbSet<BookAuthors> BookAuthors { get; set; }
        public virtual DbSet<BookCopies> BookCopies { get; set; }
        public virtual DbSet<BookCopyStatuses> BookCopyStatuses { get; set; }
        public virtual DbSet<Books> Books { get; set; }
        public virtual DbSet<CardStatuses> CardStatuses { get; set; }
        public virtual DbSet<Covers> Covers { get; set; }
        public virtual DbSet<Employees> Employees { get; set; }
        public virtual DbSet<EmployeesAuthorization> EmployeesAuthorization { get; set; }
        public virtual DbSet<Genres> Genres { get; set; }
        public virtual DbSet<IssueOfBooks> IssueOfBooks { get; set; }
        public virtual DbSet<LibraryCards> LibraryCards { get; set; }
        public virtual DbSet<Positions> Positions { get; set; }
        public virtual DbSet<Publishers> Publishers { get; set; }
        public virtual DbSet<Readers> Readers { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Authors>()
                .HasMany(e => e.BookAuthors)
                .WithRequired(e => e.Authors)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<BookCopies>()
                .HasMany(e => e.IssueOfBooks)
                .WithRequired(e => e.BookCopies)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<BookCopyStatuses>()
                .HasMany(e => e.BookCopies)
                .WithRequired(e => e.BookCopyStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Books>()
                .HasMany(e => e.BookAuthors)
                .WithRequired(e => e.Books)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Books>()
                .HasMany(e => e.BookCopies)
                .WithRequired(e => e.Books)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CardStatuses>()
                .HasMany(e => e.LibraryCards)
                .WithRequired(e => e.CardStatuses)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Covers>()
                .HasMany(e => e.Books)
                .WithRequired(e => e.Covers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Employees>()
                .HasOptional(e => e.EmployeesAuthorization)
                .WithRequired(e => e.Employees)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Employees>()
                .HasMany(e => e.IssueOfBooks)
                .WithRequired(e => e.Employees)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Genres>()
                .HasMany(e => e.Books)
                .WithRequired(e => e.Genres)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Positions>()
                .HasMany(e => e.Employees)
                .WithRequired(e => e.Positions)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Publishers>()
                .HasMany(e => e.Books)
                .WithRequired(e => e.Publishers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Readers>()
                .HasMany(e => e.IssueOfBooks)
                .WithRequired(e => e.Readers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Readers>()
                .HasOptional(e => e.LibraryCards)
                .WithRequired(e => e.Readers)
                .WillCascadeOnDelete();
        }
    }
}
