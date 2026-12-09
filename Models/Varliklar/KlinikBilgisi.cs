namespace VetKlinik.Models.Varliklar;

public class KlinikBilgisi
{
    public int Id { get; set; }
    public string KlinikAdi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public TimeOnly MesaiBaslangic { get; set; }
    public TimeOnly MesaiBitis { get; set; }
}
