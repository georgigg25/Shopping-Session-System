namespace ShoppingSessionSystem.Web.Models.ViewModels.Product
{
    public class ProductSelectionViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public int QuantityAvailable { get; set; }
        public int SelectedQuantity { get; set; }
    }

}
