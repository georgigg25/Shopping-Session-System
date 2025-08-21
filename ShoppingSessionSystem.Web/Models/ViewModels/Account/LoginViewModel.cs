using System.ComponentModel.DataAnnotations;

namespace ShoppingSessionSystem.Web.Models.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required] public string Username { get; set; }
        [Required] public string Password { get; set; }
        public string ReturnUrl { get; set; }
    }
}
