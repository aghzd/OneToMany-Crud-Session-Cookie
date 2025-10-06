using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.ViewModels.Blog;
using Fiorella_BackEnd_MVC.ViewModels.Category;
using Fiorella_BackEnd_MVC.ViewModels.Product;

namespace Fiorella_BackEnd_MVC.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<BlogUIVM> Blogs { get; set; }
    }
}
