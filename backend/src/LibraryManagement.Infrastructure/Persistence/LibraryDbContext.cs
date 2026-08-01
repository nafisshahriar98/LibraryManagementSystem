using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Persistence;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureBranches(modelBuilder);
        ConfigureBooks(modelBuilder);
        ConfigureMembers(modelBuilder);
        ConfigureBorrowRecords(modelBuilder);
        ConfigureReservations(modelBuilder);
        ConfigureUsers(modelBuilder);
    }

    private static void ConfigureBranches(ModelBuilder modelBuilder)
    {
        var branch = modelBuilder.Entity<Branch>();

        branch.ToTable("Branches");
        branch.HasKey(x => x.Id);
        branch.Property(x => x.Name).HasMaxLength(150).IsRequired();
        branch.Property(x => x.Code).HasMaxLength(20).IsRequired();
        branch.Property(x => x.Address).HasMaxLength(300).IsRequired();
        branch.Property(x => x.Phone).HasMaxLength(30).IsRequired();
        branch.HasIndex(x => x.Code).IsUnique();
    }

    private static void ConfigureBooks(ModelBuilder modelBuilder)
    {
        var book = modelBuilder.Entity<Book>();

        book.ToTable("Books");
        book.HasKey(x => x.Id);
        book.Property(x => x.Title).HasMaxLength(200).IsRequired();
        book.Property(x => x.Author).HasMaxLength(150).IsRequired();
        book.Property(x => x.Isbn).HasMaxLength(20).IsRequired();
        book.Property(x => x.Category).HasMaxLength(100).IsRequired();
        book.HasIndex(x => x.Isbn).IsUnique();
        book.HasIndex(x => x.BranchId);
        book.HasOne<Branch>()
    .WithMany()
    .HasForeignKey(x => x.BranchId)
    .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureMembers(ModelBuilder modelBuilder)
    {
        var member = modelBuilder.Entity<Member>();

        member.ToTable("Members");
        member.HasKey(x => x.Id);
        member.Property(x => x.MemberNumber).HasMaxLength(30).IsRequired();
        member.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        member.Property(x => x.Email).HasMaxLength(200).IsRequired();
        member.Property(x => x.Phone).HasMaxLength(30).IsRequired();
        member.HasIndex(x => x.MemberNumber).IsUnique();
        member.HasIndex(x => x.Email).IsUnique();
    }

    private static void ConfigureBorrowRecords(ModelBuilder modelBuilder)
    {
        var borrowRecord = modelBuilder.Entity<BorrowRecord>();

        borrowRecord.ToTable("BorrowRecords");
        borrowRecord.HasKey(x => x.Id);
        borrowRecord.HasIndex(x => x.MemberId);
        borrowRecord.HasIndex(x => x.BookId);

        borrowRecord.HasOne<Member>()
    .WithMany()
    .HasForeignKey(x => x.MemberId)
    .OnDelete(DeleteBehavior.Restrict);

        borrowRecord.HasOne<Book>()
            .WithMany()
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureReservations(ModelBuilder modelBuilder)
    {
        var reservation = modelBuilder.Entity<Reservation>();

        reservation.ToTable("Reservations");
        reservation.HasKey(x => x.Id);
        reservation.Property(x => x.Status).HasConversion<string>();
        reservation.HasIndex(x => new { x.BookId, x.QueuePosition });

        reservation.HasOne<Member>()
    .WithMany()
    .HasForeignKey(x => x.MemberId)
    .OnDelete(DeleteBehavior.Restrict);

        reservation.HasOne<Book>()
            .WithMany()
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        var user = modelBuilder.Entity<User>();

        user.ToTable("Users");
        user.HasKey(x => x.Id);
        user.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        user.Property(x => x.Email).HasMaxLength(200).IsRequired();
        user.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
        user.Property(x => x.Role).HasConversion<string>();
        user.HasIndex(x => x.Email).IsUnique();
    }
}
