using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Resturant_MVC.Models;
using System.Reflection.Emit;

namespace Resturant_MVC.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder
                  .Entity<ProductIngredient>()
                  .HasKey(pi=> new{pi.ProductId,pi.IngredientId});
            builder
                   .Entity<ProductIngredient>()
                   .HasOne(pi =>pi.Product)
                   .WithMany(p => p.ProductIngredients)
                   .HasForeignKey(pi=>pi.ProductId);
            builder
                   .Entity<ProductIngredient>()
                   .HasOne(pi => pi.Ingredient)
                   .WithMany(i => i.ProductIngredients)
                   .HasForeignKey(pi=>pi.IngredientId);

            // category seed
            builder.Entity<Category>().HasData(

                new Category
                {
                    Id = 1,
                    Name = "Pizza",
                    Description = "Freshly baked pizzas"
                },

                new Category
                {
                    Id = 2,
                    Name = "Burgers",
                    Description = "Delicious grilled burgers"
                },

                new Category
                {
                    Id = 3,
                    Name = "Sides",
                    Description = "Snacks and side dishes"
                },

                new Category
                {
                    Id = 4,
                    Name = "Drinks",
                    Description = "Cold and hot beverages"
                },

                new Category
                {
                    Id = 5,
                    Name = "Desserts",
                    Description = "Sweet desserts and cakes"
                }

                );
            // product seed
            builder.Entity<Product>().HasData(

                    new Product
                    {
                        Id = 1,
                        Name = "Margherita Pizza",
                        Description = "Classic pizza with tomato sauce and mozzarella cheese",
                        Price = 180,
                        Stock = 25,
                        CategoryId = 1
                    },

                    new Product
                    {
                        Id = 2,
                        Name = "Chicken Burger",
                        Description = "Grilled chicken burger with lettuce and cheese",
                        Price = 150,
                        Stock = 30,
                        CategoryId = 2
                    },

                    new Product
                    {
                        Id = 3,
                        Name = "French Fries",
                        Description = "Crispy golden fries",
                        Price = 60,
                        Stock = 50,
                        CategoryId = 3
                    },

                    new Product
                    {
                        Id = 4,
                        Name = "Cola",
                        Description = "Cold soft drink",
                        Price = 35,
                        Stock = 100,
                        CategoryId = 4
                    },

                    new Product
                    {
                        Id = 5,
                        Name = "Chocolate Cake",
                        Description = "Rich chocolate dessert cake",
                        Price = 90,
                        Stock = 15,
                        CategoryId = 5
                    }

                  );
            // ingredient seed
            builder.Entity<Ingredient>().HasData(

                    new Ingredient
                    {
                        IngredientId = 1,
                        Name = "Mozzarella Cheese",
                        Description = "Fresh mozzarella cheese"
                    },

                    new Ingredient
                    {
                        IngredientId = 2,
                        Name = "Tomato Sauce",
                        Description = "Classic Italian tomato sauce"
                    },

                    new Ingredient
                    {
                        IngredientId = 3,
                        Name = "Chicken",
                        Description = "Grilled chicken pieces"
                    },

                    new Ingredient
                    {
                        IngredientId = 4,
                        Name = "Beef Patty",
                        Description = "Fresh beef burger patty"
                    },

                    new Ingredient
                    {
                        IngredientId = 5,
                        Name = "Potatoes",
                        Description = "Fresh potatoes for fries"
                    },

                    new Ingredient
                    {
                        IngredientId = 6,
                        Name = "Chocolate",
                        Description = "Dark chocolate ingredient"
                    },

                    new Ingredient
                    {
                        IngredientId = 7,
                        Name = "Lettuce",
                        Description = "Fresh green lettuce"
                    },

                    new Ingredient
                    {
                        IngredientId = 8,
                        Name = "Onion",
                        Description = "Fresh onion slices"
                    }

                );
            //product_ingredient seed
            builder.Entity<ProductIngredient>().HasData(

                // Margherita Pizza
                new ProductIngredient
                {
                    ProductId = 1,
                    IngredientId = 1
                },

                new ProductIngredient
                {
                    ProductId = 1,
                    IngredientId = 2
                },

                // Chicken Burger
                new ProductIngredient
                {
                    ProductId = 2,
                    IngredientId = 3
                },

                new ProductIngredient
                {
                    ProductId = 2,
                    IngredientId = 7
                },

                new ProductIngredient
                {
                    ProductId = 2,
                    IngredientId = 8
                },

                // French Fries
                new ProductIngredient
                {
                    ProductId = 3,
                    IngredientId = 5
                },

                // Chocolate Cake
                new ProductIngredient
                {
                    ProductId = 5,
                    IngredientId = 6
                }

            );
        }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> Items { get; set; } 
        public DbSet<Product> Products { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }

        public DbSet<ProductIngredient> ProductIngredients { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<AppUser> Users {  get; set; }


    }
}
