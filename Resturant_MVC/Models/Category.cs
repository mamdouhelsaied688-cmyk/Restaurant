using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Resturant_MVC.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        [ValidateNever]
        public ICollection<Product> Products { get; set; }
    }
}