using Fiorella_BackEnd_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fiorella_BackEnd_MVC.ViewComponents
{
    public class HeaderViewComponent:ViewComponent
    {
        private readonly ISettingService _settingService;
        public HeaderViewComponent(ISettingService settingService)
        {
            _settingService = settingService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        { 
            var setting = await _settingService.GetAsync();
            return await Task.FromResult(View(setting));
        }
    }
}
