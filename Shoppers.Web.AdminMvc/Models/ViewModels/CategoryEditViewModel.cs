using System.ComponentModel.DataAnnotations;
namespace Shoppers.Web.AdminMvc.Models.ViewModels;
public class CategoryEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public required string Name { get; set; } // required eklendi

    [Display(Name = "Açıklama")]
    [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir.")]
    public string Description { get; set; } = string.Empty;
}