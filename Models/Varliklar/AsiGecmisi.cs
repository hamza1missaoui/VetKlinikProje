namespace VetKlinik.Models.Varliklar;

public class AsiGecmisi
{
    public int Id { get; set; }
    public int HastaHayvanId { get; set; }
    public HastaHayvan? HastaHayvan { get; set; }
    public string AsiIsmi { get; set; } = string.Empty;
    public DateOnly UygulamaTarihi { get; set; }
    public DateOnly? TekrarTarihi { get; set; }
}
