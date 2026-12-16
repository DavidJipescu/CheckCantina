using CheckCantina.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CheckCantina.Web.Data;

/// <summary>
/// Contextul Entity Framework Core pentru baza de date PostgreSQL a aplicației CheckCantina.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Cantina> Cantinas => Set<Cantina>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<PortionOrder> PortionOrders => Set<PortionOrder>();
    public DbSet<PortionOrderItem> PortionOrderItems => Set<PortionOrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUser(modelBuilder);
        ConfigureCantina(modelBuilder);
        ConfigureMenuItem(modelBuilder);
        ConfigureReview(modelBuilder);
        ConfigureCoupon(modelBuilder);
        ConfigurePortionOrder(modelBuilder);
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(256);
            entity.Property(u => u.Role).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(u => u.CreatedAtUtc).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
        });
    }

    private static void ConfigureCantina(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cantina>(entity =>
        {
            entity.ToTable("cantinas");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(120);
            entity.Property(c => c.Location).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Schedule).IsRequired().HasMaxLength(100);
            entity.Property(c => c.CreatedAtUtc).IsRequired();
            entity.Property(c => c.UpdatedAtUtc).IsRequired();
            entity.HasIndex(c => c.Name);

            entity.HasMany(c => c.MenuItems)
                .WithOne(m => m.Cantina)
                .HasForeignKey(m => m.CantinaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(c => c.Reviews)
                .WithOne(r => r.Cantina)
                .HasForeignKey(r => r.CantinaId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureMenuItem(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.ToTable("menu_items");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Name).IsRequired().HasMaxLength(120);
            entity.Property(m => m.Category).IsRequired().HasConversion<string>().HasMaxLength(50);
            entity.Property(m => m.Price).IsRequired().HasPrecision(10, 2);
            entity.Property(m => m.AvailablePortions).IsRequired();
            entity.Property(m => m.IsAvailable).IsRequired().HasDefaultValue(true);
            entity.Property(m => m.UpdatedAtUtc).IsRequired();
            entity.HasIndex(m => m.CantinaId);
        });
    }

    private static void ConfigureReview(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("reviews");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.AuthorName).IsRequired().HasMaxLength(80);
            entity.Property(r => r.FoodRating).IsRequired();
            entity.Property(r => r.StaffRating).IsRequired();
            entity.Property(r => r.ExperienceRating).IsRequired();
            entity.Property(r => r.HallRating).IsRequired();
            entity.Property(r => r.Comment).IsRequired().HasMaxLength(500);
            entity.Property(r => r.CreatedAtUtc).IsRequired();
            entity.HasIndex(r => new { r.CantinaId, r.CreatedAtUtc });
        });
    }

    private static void ConfigureCoupon(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.ToTable("coupons");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Title).IsRequired().HasMaxLength(120);
            entity.Property(c => c.Description).IsRequired().HasMaxLength(300);
            entity.Property(c => c.DiscountLabel).IsRequired().HasMaxLength(40);
            entity.Property(c => c.Code).IsRequired().HasMaxLength(32);
            entity.Property(c => c.CantinaScope).IsRequired().HasMaxLength(100);
            entity.Property(c => c.ExpiresAtUtc).IsRequired();
            entity.Property(c => c.IsActive).IsRequired().HasDefaultValue(true);
            entity.HasIndex(c => c.Code).IsUnique();
        });
    }

    private static void ConfigurePortionOrder(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PortionOrder>(entity =>
        {
            entity.ToTable("portion_orders");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.TotalPrice).IsRequired().HasPrecision(10, 2);
            entity.Property(o => o.PickupCode).IsRequired().HasMaxLength(20);
            entity.Property(o => o.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(o => o.CreatedAtUtc).IsRequired();
            entity.HasIndex(o => new { o.UserId, o.CreatedAtUtc });

            entity.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(o => o.Cantina)
                .WithMany()
                .HasForeignKey(o => o.CantinaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(o => o.Items)
                .WithOne(i => i.PortionOrder)
                .HasForeignKey(i => i.PortionOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PortionOrderItem>(entity =>
        {
            entity.ToTable("portion_order_items");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Quantity).IsRequired();
            entity.Property(i => i.UnitPrice).IsRequired().HasPrecision(10, 2);

            entity.HasOne(i => i.MenuItem)
                .WithMany()
                .HasForeignKey(i => i.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
