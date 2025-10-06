using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels.Product;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ProductUIVM>> GetAllAsync()
        {
            var products = await _context.Products.Include(p => p.Images).ToListAsync();
            var productVMs = products.Select(m => new ProductUIVM
            {
                Id = m.Id,
                Name = m.Name,
                Price = m.Price,
                CategoryId=m.CategoryId,
                MainImage = m.Images.Where(m => m.IsMain).FirstOrDefault().Image,
            });
            return productVMs;
        }
    }
}
