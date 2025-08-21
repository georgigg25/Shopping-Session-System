using System.ComponentModel.DataAnnotations;

namespace ShoppingSessionSystem.Web.Models.ViewModels.Product
{
    namespace ShoppingSessionSystem.Web.ViewModels
    {
        public class ProductViewModel
        {
            public int ProductId { get; set; }

            [Required(ErrorMessage = "Product name is required")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Product name must be between 2 and 100 characters")]
            public string ProductName { get; set; }

            [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
            public string Description { get; set; }

            [Required(ErrorMessage = "Price is required")]
            [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10000.00")]
            [DataType(DataType.Currency)]
            public double Price { get; set; }

            [Display(Name = "Available Quantity")]
            public int QuantityAvailable { get; set; }

            [Display(Name = "Shop")]
            public string ShopName { get; set; }

            [Display(Name = "Selected Quantity")]
            [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")]
            public int SelectedQuantity { get; set; }
        }
    }
}
