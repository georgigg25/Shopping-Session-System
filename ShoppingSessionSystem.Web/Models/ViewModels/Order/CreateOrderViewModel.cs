using ShoppingSessionSystem.Web.Models.ViewModels.Product;

namespace ShoppingSessionSystem.Web.Models.ViewModels.Order
{
    public class CreateOrderViewModel
    {
        public int SessionId { get; set; }
        public string ShopName { get; set; }
        public List<ProductSelectionViewModel> Products { get; set; }
    }

}
