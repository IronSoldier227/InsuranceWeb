using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.API.Models;
using ServiceDesk.API.Domain;

namespace ServiceDesk.API.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Tariff> Tariffs => Set<Tariff>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Tariff>()
            .HasIndex(t => t.Name)
            .IsUnique();

        builder.Entity<Tariff>()
            .Property(t => t.Price)
            .HasPrecision(18, 2);
        builder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(v => v.PlateNumber).IsUnique();
            entity.HasIndex(v => v.VinNumber).IsUnique(); 

            entity.HasOne(v => v.Owner)
                  .WithMany()
                  .HasForeignKey(v => v.OwnerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Claim>(entity =>
        {
            entity.HasOne(c => c.Tariff)
                  .WithMany()
                  .HasForeignKey(c => c.TariffId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Vehicle)
                  .WithMany()
                  .HasForeignKey(c => c.VehicleId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Author)
                  .WithMany()
                  .HasForeignKey(c => c.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Assignee)
                  .WithMany()
                  .HasForeignKey(c => c.AssigneeId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(c => c.Policy)
                  .WithOne(p => p.Claim)
                  .HasForeignKey<Policy>(p => p.ClaimId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Policy>(entity =>
        {
            entity.HasIndex(p => p.PolicyNumber).IsUnique();
            entity.Property(p => p.Price).HasPrecision(18, 2);
        });

        builder.Entity<AuditLog>(entity =>
        {
            entity.Property(a => a.ActorId).IsRequired();
            entity.Property(a => a.ActorRole).IsRequired().HasMaxLength(50);
            entity.Property(a => a.Action).IsRequired().HasMaxLength(200);
            entity.Property(a => a.Subject).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Details).IsRequired();
        });

        builder.Entity<Notification>(entity =>
        {
            entity.HasOne(n => n.User)
                  .WithMany()
                  .HasForeignKey(n => n.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(n => n.Title).IsRequired().HasMaxLength(200);
            entity.Property(n => n.Message).IsRequired();
            entity.Property(n => n.CreatedAt).IsRequired();
        });
    }
}
