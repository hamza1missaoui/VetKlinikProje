using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

public class KlinikBilgisiFormu
{
    [Required(ErrorMessage = "Klinik adı zorunludur.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Klinik adı 2 ile 120 karakter arasında olmalıdır.")]
    [Display(Name = "Klinik Adı")]
    public string KlinikAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [StringLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string Telefon { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres alanı zorunludur.")]
    [StringLength(250, ErrorMessage = "Adres en fazla 250 karakter olabilir.")]
    [Display(Name = "Adres")]
    public string Adres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesai başlangıç saati zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Mesai Başlangıç")]
    public TimeOnly MesaiBaslangic { get; set; }

    [Required(ErrorMessage = "Mesai bitiş saati zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Mesai Bitiş")]
    public TimeOnly MesaiBitis { get; set; }
}
