using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Resturant_MVC.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount {  get; set; }

        public string UserId { get; set; }
        [ValidateNever]
        public AppUser User { get; set; }
        [ValidateNever]
        public ICollection<OrderItem> Items { get; set; }

    }
}
