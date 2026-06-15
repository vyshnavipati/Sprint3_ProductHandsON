using Microsoft.EntityFrameworkCore;
using ProductApp.Api.Models;


namespace ProductApp.Api.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)

        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .HasData(
                    new Product { Id = 1, Name = "Redmi", Description = "Android mobile phone", Price = 15000, Stock = 20, SupplierId = 1 },
                    new Product { Id = 2, Name = "One plus", Description = "Android mobile phone", Price = 20000, Stock = 15, SupplierId = 2 },
                    new Product { Id = 3, Name = "Apple", Description = "Android mobile phone", Price = 20000, Stock = 10, SupplierId = 2 }

                    );

            modelBuilder.Entity<Supplier>()
                .HasData(
                    new Supplier { SupplierId = 1, Name = "ABC", Country = "India", Email = "abc@gmail.com" },
                    new Supplier { SupplierId = 2, Name = "Tecz", Country = "US", Email = "TEZ@GMil.com" }
                );


        }
    }
}