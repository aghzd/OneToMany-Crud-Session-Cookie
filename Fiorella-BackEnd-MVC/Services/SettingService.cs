using Fiorella_BackEnd_MVC.Data;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Fiorella_BackEnd_MVC.ViewModels.Setting;
using Microsoft.EntityFrameworkCore;

namespace Fiorella_BackEnd_MVC.Services
{
    public class SettingService : ISettingService
    {
        private readonly AppDbContext _context;
        public SettingService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<SettingUIVM> GetAsync()
        {
            var setting = await _context.Settings.Select(s => new SettingUIVM
            {
                HeaderLogo = s.HeaderLogo,
                Phone = s.Phone,
                Email = s.Email 
            }).FirstOrDefaultAsync();
            return setting;
        }
    }
}
