using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(m=>m.Category)
                                                  .Include(m=>m.Images)
                                                  .ToListAsync();
            var model = products.Select(p => new ProductVM
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.Category.Name,
                MainImage = p.Images.FirstOrDefault(m => m.IsMain).Image,
                Description = p.Description
            }).ToList();
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories.Select(c=> new SelectListItem
                                         {
                                            Value = c.Id.ToString(),
                                            Text = c.Name
                                          }).ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductVM model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _context.Categories.ToListAsync();
                ViewBag.Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();
                return View(model);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
