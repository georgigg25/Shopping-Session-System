using System.ComponentModel.DataAnnotations;

namespace ShoppingSessionSystem.Web.Models.ViewModels.Session
{
    public class CreateSessionViewModel
    {
        public int ShopId { get; set; }
        public string ShopName { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public double MinimumPrice { get; set; }
    }


}
