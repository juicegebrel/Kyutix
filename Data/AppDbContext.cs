using Kyutix.Models;
using Microsoft.EntityFrameworkCore;

namespace Kyutix.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Design> Designs => Set<Design>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<AppUser>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(200);
            e.Property(u => u.DisplayName).HasMaxLength(60);
            e.Property(u => u.Role).HasMaxLength(20);
        });

        b.Entity<Design>(e =>
        {
            e.Property(d => d.Category).HasConversion<string>().HasMaxLength(20);
            e.Property(d => d.Title).HasMaxLength(80);
            e.HasOne(d => d.Seller).WithMany(u => u.Designs).HasForeignKey(d => d.SellerId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(d => new { d.IsActive, d.IsVisible, d.Category });
        });

        b.Entity<Appointment>(e =>
        {
            e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            e.Ignore(a => a.EndsAt);
            e.HasOne(a => a.Design).WithMany().HasForeignKey(a => a.DesignId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Buyer).WithMany().HasForeignKey(a => a.BuyerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Seller).WithMany().HasForeignKey(a => a.SellerId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(a => new { a.SellerId, a.StartsAt });
            e.Property(a => a.StartsAt)
                .HasColumnType("timestamp without time zone")
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Unspecified),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Unspecified));
        });
    }
}
