namespace Fiorella_BackEnd_MVC.ViewModels.Product
{
    public class ProductDetailVM
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string CategoryName { get; set; }
        public List<ProductImageVM> Images { get; set; }
    }
}
