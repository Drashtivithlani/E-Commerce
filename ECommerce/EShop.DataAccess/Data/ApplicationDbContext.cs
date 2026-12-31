using System;
using System.Collections.Generic;
using System.Text;
using EShop.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EShop.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<ShoppingCart> ShoppingCarts { get; set; }

        public DbSet<OrderHeader> OrderHeaders { get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }

        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<Company> Companies { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Action", DisplayOrder = 1 },
                new Category { Id = 2, Name = "RomCom", DisplayOrder = 2 },
                new Category { Id = 3, Name = "History", DisplayOrder = 3 }
                );
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Title = "Die Hard", Description="This is an related to action",Price= 100,CategoryId=1},
                new Product { Id = 2, Title = "Unhitched", Description = "This is for the one's who enjoy romantic comedy",Price=200,CategoryId=2 },
                new Product { Id = 3, Title = "The Matrix", Description = "This is an action matrix", Price=150,CategoryId=1 },
                new Product { Id = 4, Title = "Gladiator", Description = "History lovers here what you need", Price = 200, CategoryId = 3 },
                new Product { Id = 5, Title = "Jack and Jill", Description = "Romcom of 2 young friends", Price = 150, CategoryId = 2 },
                new Product { Id = 6, Title = "Damsel", Description = "An Action World", Price = 300, CategoryId = 1 }

                );
        }
    }
}
