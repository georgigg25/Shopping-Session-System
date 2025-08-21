using ShoppingSessionSystem.Web.Models.ViewModels.Product;

namespace ShoppingSessionSystem.Web.Models.ViewModels.Order
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }
        public string UserName { get; set; }
        public double OrderTotal { get; set; }
        public List<OrderProductViewModel> Products { get; set; } = new List<OrderProductViewModel>();
    }

    public class OrderProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double TotalPrice => Quantity * Price;
    }


}
