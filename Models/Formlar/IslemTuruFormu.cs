using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

public class IslemTuruFormu
{
    public int Id { get; set; }

    [Required(ErrorMessage = "İşlem başlığı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "İşlem başlığı 2 ile 100 karakter arasında olmalıdır.")]
    [Display(Name = "İşlem Başlığı")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Süre alanı zorunludur.")]
    [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
    [Display(Name = "Süre (Dakika)")]
    public int SureDk { get; set; } = 20;

    [Required(ErrorMessage = "Ücret alanı zorunludur.")]
    [Range(1, 100000, ErrorMessage = "Ücret 1 ile 100.000 TL arasında olmalıdır.")]
    [Display(Name = "Ücret (TL)")]
    public decimal Fiyat { get; set; }
}
