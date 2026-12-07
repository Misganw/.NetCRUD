using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Department).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Salary).HasPrecision(18, 2);
            entity.Property(e => e.CreatedAtUtc).IsRequired();

            // One User <-> one Employee (UserId is nullable and unique)
            entity
                .HasOne(e => e.User)
                .WithOne(u => u.Employee)
                .HasForeignKey<Employee>(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => e.UserId).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.UserEmail).IsRequired().HasMaxLength(200);
            entity.HasIndex(u => u.UserEmail).IsUnique();
            entity.Property(u => u.HashPassword).IsRequired().HasMaxLength(255);
            entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(u => u.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(u => u.IsVerified).HasDefaultValue(false);
            entity.Property(u => u.HashOtp).HasMaxLength(255);
            entity
                .Property(u => u.OtpPurpose)
                .HasConversion<string>()
                .HasMaxLength(150)
                .IsRequired();
        });
    }
}
