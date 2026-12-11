using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

public class AsiFormu
{
    public int Id { get; set; }

    public int HastaHayvanId { get; set; }

    [Required(ErrorMessage = "Aşı ismi zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Aşı ismi 2 ile 100 karakter arasında olmalıdır.")]
    [Display(Name = "Aşı İsmi")]
    public string AsiIsmi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uygulama tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Uygulama Tarihi")]
    public DateOnly UygulamaTarihi { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [DataType(DataType.Date)]
    [Display(Name = "Tekrar Tarihi (İsteğe Bağlı)")]
    public DateOnly? TekrarTarihi { get; set; }
}
