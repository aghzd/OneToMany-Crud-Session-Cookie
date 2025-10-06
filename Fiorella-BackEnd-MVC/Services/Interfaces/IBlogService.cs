using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.ViewModels.Blog;

namespace Fiorella_BackEnd_MVC.Services.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogUIVM>> GetAllAsync(int? take = null);
        Task<BlogDetailUIVM> GetByIdAsync(int id);
        Task<List<Blog>> GetAllBlogsAsync();
    }
}
