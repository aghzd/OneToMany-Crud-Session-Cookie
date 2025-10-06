using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.ViewModels.Category;

namespace Fiorella_BackEnd_MVC.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIVM>> GetAllUIAsync();
        Task<IEnumerable<CategoryVM>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task CreateAsync(CategoryCreateVM request);
        Task EditAsync(Category dbCategory, CategoryEditVM request);
        Task DeleteAsync(Category category);
    }
}
