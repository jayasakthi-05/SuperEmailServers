using Microsoft.EntityFrameworkCore;
using SuperEmailServers.Mvc.Models;

namespace SuperEmailServers.Mvc.Data;

/// <summary>
/// Application database context storing email service and migration enquiries.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<EmailServiceEnquiry> EmailServiceEnquiries => Set<EmailServiceEnquiry>();
    public DbSet<EmailMigrationEnquiry> EmailMigrationEnquiries => Set<EmailMigrationEnquiry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EmailServiceEnquiry>(entity =>
        {
            entity.ToTable("EmailServiceEnquiries");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ReferenceCode).IsUnique();
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<EmailMigrationEnquiry>(entity =>
        {
            entity.ToTable("EmailMigrationEnquiries");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ReferenceCode).IsUnique();
            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
