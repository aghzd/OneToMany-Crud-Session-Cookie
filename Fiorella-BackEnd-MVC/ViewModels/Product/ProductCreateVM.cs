using System.ComponentModel.DataAnnotations;

namespace Fiorella_BackEnd_MVC.ViewModels.Product
{
    public class ProductCreateVM
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public List<IFormFile> Images { get; set; }
        public int CategoryId { get; set; }

    }
}
