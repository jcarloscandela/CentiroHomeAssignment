using CentiroHomeAssignment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CentiroHomeAssignment.Infrastructure.Data
{
    /// <summary>
    /// Entity Framework DbContext for managing orders in the in-memory database
    /// </summary>
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Order entity
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OrderNumber).IsUnique();

                // Configure one-to-many relationship
                entity.HasMany(e => e.OrderLines)
                    .WithOne(e => e.Order)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure OrderLine entity
            modelBuilder.Entity<OrderLine>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.OrderNumber, e.OrderLineNumber });
            });
        }
    }
}
