using Fiorella_BackEnd_MVC.Models;
using Fiorella_BackEnd_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fiorella_BackEnd_MVC.ViewComponents
{
    public class SliderViewComponent:ViewComponent
    {
        private readonly ISliderService _sliderService;
        public SliderViewComponent(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            IEnumerable<Slider> sliders = await _sliderService.GetAllAsync();
            SliderInfo sliderInfo = await _sliderService.GetInfoAsync();
            SliderVCVM response = new()
            {
                Sliders = sliders,
                SliderInfo = sliderInfo
            };
            return await Task.FromResult(View(response));
        }
    }


    public class SliderVCVM 
    {
        public IEnumerable<Slider> Sliders { get; set; }
        public SliderInfo SliderInfo { get; set; }
    }

}
