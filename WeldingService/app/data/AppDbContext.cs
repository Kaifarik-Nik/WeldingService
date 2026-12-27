using Microsoft.EntityFrameworkCore;
using WeldingService.Models;

namespace WeldingService.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<PortfolioWork> PortfolioWorks => Set<PortfolioWork>();
    public DbSet<WorkPhoto> WorkPhotos => Set<WorkPhoto>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Category>().HasIndex(c => c.Title).IsUnique();
        model.Entity<Customer>().ToTable(t => t.HasCheckConstraint("customer_contact",
            """COALESCE(NULLIF(btrim("Phone"), ''), NULLIF(btrim("Email"), ''), NULLIF(btrim("VkProfile"), '')) IS NOT NULL"""));
        var orders = model.Entity<Order>();
        orders.Property(o => o.AgreedPrice).HasPrecision(14, 2);
        orders.HasIndex(o => o.PlannedStart);
        orders.ToTable(t =>
        {
            t.HasCheckConstraint("order_dates", "\"DueDate\" >= \"PlannedStart\"");
            t.HasCheckConstraint("order_price", "\"AgreedPrice\" >= 0");
        });
        orders.HasOne(o => o.Customer).WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
        orders.HasOne(o => o.PortfolioWork).WithMany()
            .HasForeignKey(o => o.PortfolioWorkId).OnDelete(DeleteBehavior.SetNull);
    }
}