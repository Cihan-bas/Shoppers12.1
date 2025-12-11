using System.ComponentModel.DataAnnotations;
namespace Shoppers.Web.AdminMvc.Models.ViewModels;

public class CategoryCreateViewModel
{
    [Display(Name = "Kategori Adı")]
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
    public required string Name { get; set; }

    [Display(Name = "Açıklama")]
    [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir.")]
    public string Description { get; set; } = string.Empty;

    // --- YENİ EKLENEN ALANLAR ---

    [Display(Name = "Kategori Rengi")]
    [Required(ErrorMessage = "Lütfen bir renk seçiniz.")]
    public string Color { get; set; } = "#4e73df"; // Varsayılan Mavi

    [Display(Name = "İkon (FontAwesome)")]
    [Required(ErrorMessage = "İkon sınıfı zorunludur.")]
    public string IconCssClass { get; set; } = "fas fa-folder"; // Varsayılan İkon
}