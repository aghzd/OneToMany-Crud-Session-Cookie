using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context= context;  
        }
        public async Task<IEnumerable<Slider>> GetAllAsync()
        {
            return await _context.Sliders.ToListAsync();
        }   
        public async Task<SliderInfo> GetInfoAsync()
        {
            return await _context.SliderInfos.FirstOrDefaultAsync();
        }
    }
}
