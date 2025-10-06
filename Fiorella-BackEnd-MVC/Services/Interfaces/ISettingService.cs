using Fiorella_BackEnd_MVC.ViewModels.Setting;

namespace Fiorella_BackEnd_MVC.Services.Interfaces
{
    public interface ISettingService
    {
        Task<SettingUIVM> GetAsync();
    }
}
