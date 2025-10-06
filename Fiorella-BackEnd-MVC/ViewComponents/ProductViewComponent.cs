using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels.Category;
using Fiorella_BackEnd_MVC.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;

namespace Fiorella_BackEnd_MVC.ViewComponents
{
    public class ProductViewComponent:ViewComponent
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public ProductViewComponent(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            IEnumerable<CategoryUIVM> categories = await _categoryService.GetAllUIAsync();
            IEnumerable<ProductUIVM> products = await _productService.GetAllAsync();
           
            ProductVCVM response = new()
            {
                Categories = categories,
                Products = products
            };
            return await Task.FromResult(View(response));
        }
    }
    public class ProductVCVM
    {
        public IEnumerable<CategoryUIVM> Categories { get; set; }
        public IEnumerable<ProductUIVM> Products { get; set; }
    }
}
