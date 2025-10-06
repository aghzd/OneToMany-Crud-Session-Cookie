using System.ComponentModel.DataAnnotations;

namespace Fiorella_BackEnd_MVC.ViewModels.Category
{
    public class CategoryCreateVM
    {
        [Required(ErrorMessage ="Input required")]
        [MaxLength(20,ErrorMessage ="Name max length must be 20")]
        public string Name { get; set; }
    }
}
