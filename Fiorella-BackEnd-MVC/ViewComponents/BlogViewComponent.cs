using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.Services;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels.Blog;
using Microsoft.AspNetCore.Mvc;

namespace Fiorella_BackEnd_MVC.ViewComponents
{
    public class BlogViewComponent:ViewComponent
    {
        private readonly IBlogService _blogService;
        public BlogViewComponent(IBlogService blogService)
        {
            _blogService = blogService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            IEnumerable<BlogUIVM> blogs = await _blogService.GetAllAsync(3);
            return await Task.FromResult(View(blogs));
        }
    }
}
