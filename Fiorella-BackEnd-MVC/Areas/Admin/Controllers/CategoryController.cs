using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels.Category;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var response = await _categoryService.GetAllAsync();
            return View(response);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateVM request)
        {
            if (!ModelState.IsValid)
                return View();

            await _categoryService.CreateAsync(request);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetByIdAsync(id); 
            _categoryService.DeleteAsync(category); 
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();
            var model = new CategoryVM
            {
                Name = category.Name
            };
            return View(category);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
           var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();
            var model = new CategoryEditVM
            {
                Name = category.Name
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryEditVM request)
        {
            if (!ModelState.IsValid) return View();
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();
           await _categoryService.EditAsync(category, request);
            return RedirectToAction(nameof(Index));
        }
    }
}