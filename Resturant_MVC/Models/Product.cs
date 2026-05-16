using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Resturant_MVC.Models
{
    public class Product
    {
        public Product()
        {
            ProductIngredients = new List<ProductIngredient>();
        }
        public int Id {  get; set; }
        public string Name { get; set; } = string.Empty;
        public string ?Description { get; set; }
        public decimal Price { get; set; }
        public int Stock {  get; set; }
        
        public int CategoryId {  get; set; }

        public string ImageUrl { get; set; } = "https://crumbwire.com/wp-content/uploads/2025/11/pizza-hut-gc.png";

        [NotMapped]
        public IFormFile ? ImageFile {  get; set; }

        [ValidateNever]
        public Category Category { get; set; }
        [ValidateNever]
        public ICollection<OrderItem> OrderItems { get; set; }
        [ValidateNever]
        public ICollection<ProductIngredient> ProductIngredients { get; set; }

    }
}