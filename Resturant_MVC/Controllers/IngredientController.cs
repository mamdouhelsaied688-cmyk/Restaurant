using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Resturant_MVC.Data;
using Resturant_MVC.Helper;
using Resturant_MVC.IRepository;
using Resturant_MVC.Models;
using Resturant_MVC.Repository;

namespace Resturant_MVC.Controllers
{
    public class IngredientController : Controller
    {
        private RestaurantRepository<Ingredient> ingredients;
        public IngredientController(ApplicationDbContext context)
        {
            ingredients = new RestaurantRepository<Ingredient>(context);
        }
        public async Task<IActionResult> Index()
        {
            return View(await ingredients.GetAllAsync());
        }
        public async Task<IActionResult> Details(int id)
        {
            return View(await ingredients.GetByIdAsync(id, new Helper.QueryOption<Ingredient>()
            {
                Includes = "ProductIngredients.Product"


            }));
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create([Bind("IngredientId","Name")] Ingredient ingredient)
        {
            if (ModelState.IsValid)
            {
                
                await ingredients.AddAsync(ingredient);
                return RedirectToAction(nameof(Index));
            }
            return View(ingredient);

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            return View(await ingredients.GetByIdAsync(id, new QueryOption<Ingredient>()
            {
                Includes = "ProductIngredients.Product"
            }));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Ingredient ingredient)
        {
            await ingredients.DeleteAsync(ingredient.IngredientId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            return View(await ingredients.GetByIdAsync(id, new QueryOption<Ingredient>()
            {
                Includes ="ProductIngredients.Product"

            }));
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Ingredient ingredient)
        {
            await ingredients.UpdateAsync(ingredient);
            return RedirectToAction(nameof(Index));
        }
           
        }
    
    }

