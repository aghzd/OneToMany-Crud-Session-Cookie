using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels.Blog;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;
        public BlogService(AppDbContext context)
        {
            _context=context;
        }
        public async Task<List<Blog>> GetAllBlogsAsync()
        {
            return await _context.Blogs.ToListAsync();
        }
        public async Task<IEnumerable<BlogUIVM>> GetAllAsync(int? take = null)
        {
            IEnumerable<BlogUIVM> blogs = await _context.Blogs.OrderByDescending(m => m.Id).Select(m => new BlogUIVM
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                Image = m.Image,
                Date = m.Date
            }).ToListAsync();

            if (take is null)
                return blogs;

            return blogs.Take(take.Value);

        }

        public async Task<BlogDetailUIVM> GetByIdAsync(int id)
        {
            var blog = await _context.Blogs.FirstOrDefaultAsync(m => m.Id == id);
            if (blog == null) return null;

            return new BlogDetailUIVM
            {
                Title = blog.Title,
                Description = blog.Description,
                Image = blog.Image,
                Date = blog.Date,
                Link = blog.Link,
                ViewsCount = blog.ViewsCount
            };    
        }
    }
}
