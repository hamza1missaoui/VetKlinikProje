using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

public class HekimNotuFormu
{
    public int RandevuId { get; set; }

    [Required(ErrorMessage = "Hekim notu alanı zorunludur.")]
    [StringLength(1000, MinimumLength = 3, ErrorMessage = "Hekim notu 3 ile 1000 karakter arasında olmalıdır.")]
    [Display(Name = "Muayene / Hekim Notu")]
    public string HekimNotu { get; set; } = string.Empty;
}
