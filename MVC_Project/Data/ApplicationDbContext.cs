using Microsoft.EntityFrameworkCore;
using MVC_Project.Models;

namespace MVC_Project.Data
{
    public class ApplicationDbContext : DbContext
    {      
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=MVC_Project;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Category>().HasData(
                new Category() { Id = 1, Name = "Electronics" },
                new Category() { Id = 2, Name = "Books" },
                new Category() { Id = 3, Name = "Clothing" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product() { Id = 1, Name = "Smartphone", Description = "A high-end smartphone with a sleek design.", Price = 999.99m, Rating = 4.5, Quantity = 50, CategoryId = 1 },
                new Product() { Id = 2, Name = "Laptop", Description = "A powerful laptop for work and gaming.", Price = 1499.99m, Rating = 4.7, Quantity = 30, CategoryId = 1 },
                new Product() { Id = 3, Name = "Headphones", Description = "Noise-cancelling headphones for immersive sound.", Price = 199.99m, Rating = 4.3, Quantity = 100, CategoryId = 1 },
                new Product() { Id = 4, Name = "Novel", Description = "An engaging novel that captivates readers.", Price = 19.99m, Rating = 4.8, Quantity = 200, CategoryId = 2 },
                new Product() { Id = 5, Name = "Biography", Description = "An inspiring biography of a famous personality.", Price = 24.99m, Rating = 4.6, Quantity = 150, CategoryId = 2 },
                new Product() { Id = 6, Name = "Science Fiction Book", Description = "A thrilling science fiction book set in the future.", Price = 14.99m, Rating = 4.4, Quantity = 120, CategoryId = 2 },
                new Product() { Id = 7, Name = "T-Shirt", Description = "A comfortable and stylish t-shirt for everyday wear.", Price = 29.99m, Rating = 4.2, Quantity = 80, CategoryId = 3 },
                new Product() { Id = 8, Name = "Jeans", Description = "Classic denim jeans with a modern fit.", Price = 49.99m, Rating = 4.5, Quantity = 60, CategoryId = 3 },
                new Product() { Id = 9, Name = "Jacket", Description = "A warm and fashionable jacket for cold weather.", Price = 89.99m, Rating = 4.7, Quantity = 40, CategoryId = 3 }
            );
        }
    }
}
