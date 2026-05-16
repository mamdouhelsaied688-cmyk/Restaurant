using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Resturant_MVC.Data;
using Resturant_MVC.Helper;
using Resturant_MVC.Models;
using Resturant_MVC.Repository;
using System.IO.Pipelines;
using System.Threading.Tasks;

namespace Resturant_MVC.Controllers
{
    public class ProductController : Controller
    {
        private RestaurantRepository<Product> _product;
        private RestaurantRepository<Ingredient> _ingredient;
        private RestaurantRepository<Category> _category;
        private IWebHostEnvironment _WebHostEnvironment;
        public ProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _product = new RestaurantRepository<Product>(context);
            _ingredient = new RestaurantRepository<Ingredient>(context);
            _category = new RestaurantRepository<Category>(context);
            _WebHostEnvironment = webHostEnvironment;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _product.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult>AddEdit(int id)
        {
            ViewBag.Ingredients = await _ingredient.GetAllAsync();
            ViewBag.Categories = await _category.GetAllAsync();

            if (id == 0)
            {
                ViewBag.Operation = "Add ";
                return View(new Product());
            }
            else
            {
                ViewBag.Operation = "Edit ";
                var product =await _product.GetByIdAsync(id, new QueryOption<Product>()
                {
                    Includes = "Category,ProductIngredients.Ingredient",
                    Where = p => p.Id == id
                });
                return View(product);
            }
        }


        public async Task<string> HandleImage(IFormFile imageFile)
        {
            if (imageFile is null)
                return null;

            string uploadsFolder = Path.Combine(_WebHostEnvironment.WebRootPath, "Images");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName =
                Guid.NewGuid().ToString() + "_" + imageFile.FileName;

            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fs);
            }

            return uniqueFileName;
        }
        [HttpPost]
        public async Task<IActionResult> AddEdit(Product product, int[] ingredientIds, int catgId)
        {
            ViewBag.Ingredients = await _ingredient.GetAllAsync();
            ViewBag.Categories = await _category.GetAllAsync();
            if (ModelState.IsValid)
            {
                product.ImageUrl =await HandleImage(product.ImageFile);   
                if(product.Id==0)
                {
                    
                    ViewBag.Ingredients = await _ingredient.GetAllAsync();
                    ViewBag.Categories = await _category.GetAllAsync();
                     product.CategoryId = catgId;
                    //add ingredients
                    foreach(int i in ingredientIds)
                    {
                        product.ProductIngredients?.Add(new ProductIngredient
                        {
                            IngredientId = i,
                            ProductId = product.Id
                        });
                    }
                     await _product.AddAsync(product);
                    return RedirectToAction("Index", "Product");
                }
                else
                {
                    var existingProduct = await _product.GetByIdAsync(product.Id, new QueryOption<Product>
                    {
                        Includes = "Category,ProductIngredients.Ingredient"
                    });
                    existingProduct.Name = product.Name;
                    existingProduct.Description = product.Description;
                    existingProduct.CategoryId = catgId;
                    existingProduct.Price = product.Price;
                    existingProduct.Stock = product.Stock;
                   
                    existingProduct.ProductIngredients?.Clear();
                    foreach(int i in ingredientIds)
                    {
                        existingProduct.ProductIngredients?.Add(new ProductIngredient()
                        {
                            IngredientId=i, 
                            ProductId = product.Id
                        });
                    }
                    try
                    {
                        await _product.UpdateAsync(existingProduct);
                    }
                    catch (Exception ex)
                    {

                        ModelState.AddModelError("", "Error:"+ex.GetBaseException().Message);
                        ViewBag.Ingredients = await _ingredient.GetAllAsync();
                        ViewBag.Categories = await _category.GetAllAsync();
                        return View(product);
                    }
                    return RedirectToAction("Index", "Product");
                }
            }
            else
            {
                return View(product);
            }
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _product.DeleteAsync(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Product Not Found");
                return RedirectToAction("Index");
            }
        }


    }
}
