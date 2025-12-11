using System.ComponentModel.DataAnnotations;
namespace Shoppers.Web.AdminMvc.Models.ViewModels;

    public class CategoryDeleteViewModel
    {

        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
    }


