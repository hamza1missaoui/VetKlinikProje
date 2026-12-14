using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models.Formlar;

// Gereksinim 4: Randevu tarihinin gecmis olmamasini denetleyen ozel dogrulama niteligi
public class GelecekTarihOlmaliAttribute : ValidationAttribute
{
    public GelecekTarihOlmaliAttribute()
    {
        ErrorMessage = "Geçmiş bir tarih seçilemez.";
    }

    public override bool IsValid(object? value)
    {
        if (value == null)
        {
            return true;
        }

        var bugun = DateOnly.FromDateTime(DateTime.Today);

        if (value is DateOnly tarih)
        {
            return tarih >= bugun;
        }

        if (value is DateTime tarihSaat)
        {
            return DateOnly.FromDateTime(tarihSaat) >= bugun;
        }

        return true;
    }
}
