using Fiorella_BackEnd_MVC.Models;

namespace Fiorella_BackEnd_MVC.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<Slider>> GetAllAsync();
        Task<SliderInfo> GetInfoAsync();
    }
}
