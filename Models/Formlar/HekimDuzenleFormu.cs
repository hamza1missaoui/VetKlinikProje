using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

public class HekimDuzenleFormu
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad alanı zorunludur.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad 2 ile 50 karakter arasında olmalıdır.")]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad alanı zorunludur.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad 2 ile 50 karakter arasında olmalıdır.")]
    [Display(Name = "Soyad")]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Uzmanlık alanı 2 ile 150 karakter arasında olmalıdır.")]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    public string Eposta { get; set; } = string.Empty;

    public List<int> SeciliIslemIdleri { get; set; } = new();
}
