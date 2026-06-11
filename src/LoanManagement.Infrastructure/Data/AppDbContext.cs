using LoanManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<LoanSchedule> LoanSchedules => Set<LoanSchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer
        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasIndex(c => c.PersonalNumber).IsUnique();
            e.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
            e.Property(c => c.LastName).IsRequired().HasMaxLength(100);
            e.Property(c => c.PersonalNumber).IsRequired().HasMaxLength(11);
            e.HasQueryFilter(c => !c.IsDeleted); // Soft delete
        });

        // Loan
        modelBuilder.Entity<Loan>(e =>
        {
            e.HasKey(l => l.Id);
            e.Property(l => l.Amount).HasColumnType("decimal(18,2)");
            e.Property(l => l.InterestRate).HasColumnType("decimal(5,2)");
            e.Property(l => l.MonthlyPayment).HasColumnType("decimal(18,2)");
            e.HasOne(l => l.Customer).WithMany(c => c.Loans)
                .HasForeignKey(l => l.CustomerId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(l => !l.IsDeleted);
        });

        // Payment
        modelBuilder.Entity<Payment>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            e.HasOne(p => p.Loan).WithMany(l => l.Payments)
                .HasForeignKey(p => p.LoanId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(p => !p.IsDeleted);
        });

        // LoanSchedule — optional navigation to avoid query filter conflict
        modelBuilder.Entity<LoanSchedule>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.PMT).HasColumnType("decimal(18,2)");
            e.HasOne(s => s.Loan).WithMany(l => l.Schedule)
                .HasForeignKey(s => s.LoanId).IsRequired(false).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
