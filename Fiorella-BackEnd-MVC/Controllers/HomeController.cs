using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.Services;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels;
using Fiorella_BackEnd_MVC.ViewModels.Blog;
using Fiorella_BackEnd_MVC.ViewModels.Category;
using Fiorella_BackEnd_MVC.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Fiorella_BackEnd_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBlogService _blogService;

        public HomeController(IBlogService blogService)
                              
        {
            _blogService = blogService;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<BlogUIVM> blogs = await _blogService.GetAllAsync(3);

            HomeVM response = new()
            {
                Blogs = blogs,
            };
            return View(response);
        }
    }
}   
    