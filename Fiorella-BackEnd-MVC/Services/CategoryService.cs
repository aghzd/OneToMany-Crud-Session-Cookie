using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels.Category;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CategoryCreateVM request)
        {
            await _context.Categories.AddAsync(new Category
            {
                Name = request.Name
            });
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(Category dbCategory, CategoryEditVM request)
        {
           dbCategory.Name = request.Name;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CategoryVM>> GetAllAsync()
        {
            return await _context.Categories.OrderByDescending(m=>m.Id).Select(c => new CategoryVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();
        }

        public async Task<IEnumerable<CategoryUIVM>> GetAllUIAsync()
        {
            return await _context.Categories.Select(c => new CategoryUIVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
             return await _context.Categories.FindAsync(id);
        } 
    }
}