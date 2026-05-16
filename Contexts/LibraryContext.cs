using System;
using System.Collections.Generic;
using library.Models;
using library.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace library.Contexts;

public partial class LibraryContext : DbContext
{
    public LibraryContext()
    {
    }

    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<BookCategory> BookCategories { get; set; }

    public virtual DbSet<BookCopy> BookCopies { get; set; }

    public virtual DbSet<Borrowing> Borrowings { get; set; }

    public virtual DbSet<Fine> Fines { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<Membership> Memberships { get; set; }

    public virtual DbSet<Return> Returns { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
    {
        var connectionString = "Host=localhost;Database=library;Username=postgres;Password=root";

        // 1. Create a data source builder
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableUnmappedTypes();

        // 2. Map the PostgreSQL enum types used by the model.
        dataSourceBuilder.MapEnum<BorrowingStatus>("borrowing_status");
        dataSourceBuilder.MapEnum<BookCopyStatus>("book_copy_status");
        dataSourceBuilder.MapEnum<MembershipStatus>("membership_status");
        dataSourceBuilder.MapEnum<FineStatus>("fine_status");

        // 3. Build the data source and use it
        var dataSource = dataSourceBuilder.Build();
        optionsBuilder.UseNpgsql(dataSource, o =>
        {
            o.MapEnum<BorrowingStatus>("borrowing_status");
            o.MapEnum<BookCopyStatus>("book_copy_status");
            o.MapEnum<MembershipStatus>("membership_status");
            o.MapEnum<FineStatus>("fine_status");
        });
    }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("book_copy_status", new[] { "good", "damaged", "unavailable" })
            .HasPostgresEnum("borrowing_status", new[] { "borrowed", "returned" })
            .HasPostgresEnum("fine_status", new[] { "unpaid", "paid" })
            .HasPostgresEnum("membership_status", new[] { "active", "inactive" });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("books_pkey");

            entity.ToTable("books");

            entity.HasIndex(e => e.Author, "author_index");

            entity.HasIndex(e => e.Title, "title_index");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Author)
                .HasMaxLength(50)
                .HasColumnName("author");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Isbn)
                .HasMaxLength(50)
                .HasColumnName("isbn");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Category).WithMany(p => p.Books)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_category");
        });

        modelBuilder.Entity<BookCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("book_categories_pkey");

            entity.ToTable("book_categories");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<BookCopy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("book_copies_pkey");

            entity.ToTable("book_copies");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Book).HasColumnName("book");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(50)
                .HasColumnName("serial_number");
            entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasColumnType("book_copy_status")
                    .HasDefaultValue(BookCopyStatus.good);
            entity.HasOne(d => d.BookNavigation).WithMany(p => p.BookCopies)
                .HasForeignKey(d => d.Book)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_book");
        });

        modelBuilder.Entity<Borrowing>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("borrowings_pkey");

            entity.ToTable("borrowings");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BookCopyId).HasColumnName("book_copy_id");
            entity.Property(e => e.BorrowDate).HasColumnName("borrow_date");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.MemberId).HasColumnName("member_id");
            entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasColumnType("borrowing_status")
                    .HasDefaultValue(BorrowingStatus.borrowed);
            entity.HasOne(d => d.BookCopy).WithMany(p => p.Borrowings)
                .HasForeignKey(d => d.BookCopyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_book_copy");

            entity.HasOne(d => d.Member).WithMany(p => p.Borrowings)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_member");
        });

        modelBuilder.Entity<Fine>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("fines_pkey");

            entity.ToTable("fines");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Fine1)
                .HasPrecision(10, 2)
                .HasDefaultValue(0m)
                .HasColumnName("fine");
            entity.Property(e => e.ReturnId).HasColumnName("return_id");
            entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasColumnType("fine_status")
                    .HasDefaultValue(FineStatus.Unpaid);
            entity.HasOne(d => d.Return).WithMany(p => p.Fines)
                .HasForeignKey(d => d.ReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_return");
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("members_pkey");

            entity.ToTable("members");

            entity.HasIndex(e => e.Email, "unique_email").IsUnique();

            entity.HasIndex(e => e.Phone, "unique_phone").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e=>e.Status)
                    .HasColumnName("status")
                    .HasColumnType("membership_status")
                    .HasDefaultValue(MembershipStatus.active);
            entity.Property(e => e.MembershipId).HasColumnName("membership_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .HasColumnName("phone");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Membership).WithMany(p => p.Members)
                .HasForeignKey(d => d.MembershipId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_member");
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("memberships_pkey");

            entity.ToTable("memberships");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActiveBorrowingsLimit).HasColumnName("active_borrowings_limit");
            entity.Property(e => e.BorrowDaysLimit).HasColumnName("borrow_days_limit");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Return>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("returns_pkey");

            entity.ToTable("returns");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BorrowingId).HasColumnName("borrowing_id");
            entity.Property(e => e.ReturnDate).HasColumnName("return_date");

            entity.HasOne(d => d.Borrowing).WithMany(p => p.Returns)
                .HasForeignKey(d => d.BorrowingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_borrowing");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
