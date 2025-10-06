using Fiorella_BackEnd_MVC.ViewModels.Product;

namespace Fiorella_BackEnd_MVC.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductUIVM>> GetAllAsync();
    }
}
