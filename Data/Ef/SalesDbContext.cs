using System.Data.Entity;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Data.Ef
{
    public class SalesDbContext : DbContext
    {
        public SalesDbContext() : base("name=QLBH")
        {
            // Tắt initializer mặc định – sẽ dùng migrations
            Database.SetInitializer<SalesDbContext>(null);
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }
        public DbSet<User> Users { get; set; }
     
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .HasOptional(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<OrderLine>()
                .HasRequired(l => l.Order)
                .WithMany(o => o.Lines)
                .HasForeignKey(l => l.OrderId);

            modelBuilder.Entity<OrderLine>()
                .HasRequired(l => l.Product)
                .WithMany()
                .HasForeignKey(l => l.ProductId);
        }
    }
}
