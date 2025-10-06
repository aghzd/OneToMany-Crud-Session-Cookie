using System.ComponentModel.DataAnnotations;

namespace Fiorella_BackEnd_MVC.ViewModels.Slider
{
    public class SliderCreateVM
    {
        [Required]
        public List<IFormFile> UploadImages { get; set; }
    }
}
