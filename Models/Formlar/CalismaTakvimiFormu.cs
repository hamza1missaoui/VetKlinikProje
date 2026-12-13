using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

public class CalismaTakvimiFormu
{
    public int HekimId { get; set; }

    [Required(ErrorMessage = "Gün seçimi zorunludur.")]
    [Display(Name = "Haftanın Günü")]
    public DayOfWeek HaftaninGunu { get; set; } = DayOfWeek.Monday;

    [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Başlangıç Saati")]
    public TimeOnly BaslangicSaati { get; set; } = new TimeOnly(9, 0);

    [Required(ErrorMessage = "Bitiş saati zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Bitiş Saati")]
    public TimeOnly BitisSaati { get; set; } = new TimeOnly(17, 0);
}
