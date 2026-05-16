using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Resturant_MVC.Data;
using Resturant_MVC.Helper;
using Resturant_MVC.Models;
using Resturant_MVC.Repository;
using Resturant_MVC.ViewModels;
using System.Threading.Tasks;

namespace Resturant_MVC.Controllers
{
    public class OrderController : Controller
    {
        private ApplicationDbContext _context;
        private RestaurantRepository<Order> _orders;
        private RestaurantRepository<Product> _products;
        private readonly UserManager<AppUser> _UserManager;

        public OrderController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _orders = new RestaurantRepository<Order>(context);
            _products = new RestaurantRepository<Product>(context);
            _UserManager = userManager;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel") ?? new OrderViewModel
            {
                Products = await _products.GetAllAsync(),
                OrderItems = new List<OrderItemViewModel>(),

            };
            return View(model);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddItem(int ProductId, int Quantity)
        {
            var product = await _context.Products.FindAsync(ProductId);
            if (product == null)
            {
                return NotFound();
            }
            //retrieve or create order view model from session
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel") ?? new OrderViewModel
            {
                Products = await _products.GetAllAsync(),
                OrderItems = new List<OrderItemViewModel>(),
            };
            //check if item already exists in order
            var existingItem = model.OrderItems.FirstOrDefault(i => i.ProductId == ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += Quantity;
            }
            else
            {
                model.OrderItems.Add(new OrderItemViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = Quantity
                });
            }
            model.TotalAmount = model.OrderItems.Sum(i => i.UnitPrice * i.Quantity);
            //save updated model to session
            HttpContext.Session.Set("OrderViewModel", model);
            return RedirectToAction("Create");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Cart()
        {
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel");
            if (model == null || !model.OrderItems.Any())
            {
                return RedirectToAction("Create");
            }
            return View(model);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PlaceOrder()
        {
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel");
            if (model == null || !model.OrderItems.Any())
            {
                return RedirectToAction("Create");
            }
            var order = new Order
            {
                UserId = _UserManager.GetUserId(User),
                TotalAmount = model.TotalAmount,
                Items = model.OrderItems.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.UnitPrice
                }).ToList()
            };
            await _orders.AddAsync(order);

            HttpContext.Session.Remove("OrderViewModel");
            return RedirectToAction("ViewOrders");
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ViewOrders(int ProductId)
        {
            var userId = _UserManager.GetUserId(User);
            var orders = await _orders.GetAllByIdAsync(userId, "UserId", new QueryOption<Order>
            {
                Includes = "Items.Product",
                Where = o => o.UserId == userId
            });
            return View(orders);
        }
    }
}