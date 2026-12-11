using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

public class HastaFormu
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hayvan ismi zorunludur.")]
    [StringLength(60, MinimumLength = 1, ErrorMessage = "İsim en fazla 60 karakter olabilir.")]
    [Display(Name = "İsim")]
    public string Isim { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür alanı zorunludur.")]
    [StringLength(40, ErrorMessage = "Tür en fazla 40 karakter olabilir.")]
    [Display(Name = "Tür (Kedi, Köpek vb.)")]
    public string Tur { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cins alanı zorunludur.")]
    [StringLength(60, ErrorMessage = "Cins en fazla 60 karakter olabilir.")]
    [Display(Name = "Cins")]
    public string Cins { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateOnly DogumTarihi { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(-1));

    [Required(ErrorMessage = "Ağırlık alanı zorunludur.")]
    [Range(0.1, 200, ErrorMessage = "Ağırlık 0,1 ile 200 kg arasında olmalıdır.")]
    [Display(Name = "Ağırlık (kg)")]
    public decimal AgirlikKg { get; set; }
}
