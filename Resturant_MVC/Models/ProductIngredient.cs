using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Resturant_MVC.Models
{
    public class ProductIngredient
    {
        public int IngredientId { get; set; }
        public int ProductId { get; set; }
        [ValidateNever]
        public Product Product { get; set; }
        [ValidateNever]
        public Ingredient Ingredient {  get; set; }

    }
}