using ShoppingSessionSystem.Web.Models.ViewModels.Order;

namespace ShoppingSessionSystem.Web.Models.ViewModels.Session
{
    public class SessionViewModel
    {
        public int SessionId { get; set; }
        public string ShopName { get; set; }
        public string OwnerName { get; set; }
        public DateTime Deadline { get; set; }
        public double MinimumPrice { get; set; }
        public double CurrentTotal { get; set; }
        public string Status { get; set; }
    }

    public class SessionDetailsViewModel
    {
        public int SessionId { get; set; }
        public string ShopName { get; set; }
        public string OwnerName { get; set; }
        public DateTime Deadline { get; set; }
        public double MinimumPrice { get; set; }
        public double CurrentTotal { get; set; }
        public string Status { get; set; }
        public List<OrderViewModel> Orders { get; set; } = new List<OrderViewModel>();
    }


}
