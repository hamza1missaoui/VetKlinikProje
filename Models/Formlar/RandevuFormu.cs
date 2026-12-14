using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

public class RandevuFormu
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir evcil hayvan seçiniz.")]
    [Display(Name = "Evcil Hayvan")]
    public int HastaHayvanId { get; set; }

    [Required(ErrorMessage = "İşlem türü seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir işlem türü seçiniz.")]
    [Display(Name = "İşlem Türü")]
    public int IslemTuruId { get; set; }

    [Required(ErrorMessage = "Veteriner hekim seçimi zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir veteriner hekim seçiniz.")]
    [Display(Name = "Veteriner Hekim")]
    public int HekimId { get; set; }

    [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [GelecekTarihOlmali]
    [Display(Name = "Tarih")]
    public DateOnly Tarih { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Başlangıç Saati")]
    public TimeOnly BaslangicSaati { get; set; } = new TimeOnly(10, 0);
}
