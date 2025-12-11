using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Shoppers.Web.AdminMvc.Models.ViewModels
{

    public class LoginViewModel
    {
        [Required,EmailAddress]
        public string Email { get; set; } = null!;
        [Required, DataType(DataType.Password), MinLength(4)]
        public string Password { get; set; } = null!;
    }
}

