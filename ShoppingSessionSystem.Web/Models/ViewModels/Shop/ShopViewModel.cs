using ShoppingSessionSystem.Web.Models.ViewModels.Product.ShoppingSessionSystem.Web.ViewModels;

namespace ShoppingSessionSystem.Web.Models.ViewModels.Shop
{
    public class ShopViewModel
    {
        public int ShopId { get; set; }
        public string ShopName { get; set; }
        public bool HasActiveSession { get; set; }
        public int? SessionId { get; set; }
    }

    public class ShopDetailsViewModel
    {
        public int ShopId { get; set; }
        public string ShopName { get; set; }
        public bool HasActiveSession { get; set; }
        public List<ProductViewModel> Products { get; set; }
        public int? SessionId {  get; set; }
    }

}
