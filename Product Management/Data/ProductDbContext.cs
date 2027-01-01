using Microsoft.EntityFrameworkCore;
using Product_Management.Models;

namespace Product_Management.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options)
            : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        ////Create Seed Data for Product Table
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                        new Product
                        {
                            Id = 1,
                            Name = "Smartphone",
                            Description = "Latest model smartphone with advanced features.",
                            Price = 699.99,
                            Imagepath = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?auto=format&fit=crop&w=400&q=80"

                        },
                        new Product
                        {
                            Id = 2,
                            Name = "Tablet",
                            Description = "High-resolution tablet perfect for work and play..",
                            Price = 399.99,
                            Imagepath = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=400&q=80"
                        }
                );
        }
        
    }
}
