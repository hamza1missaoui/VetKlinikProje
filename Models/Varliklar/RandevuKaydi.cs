namespace VetKlinik.Models.Varliklar;

public class RandevuKaydi
{
    public int Id { get; set; }
    public int HastaHayvanId { get; set; }
    public HastaHayvan? HastaHayvan { get; set; }
    public int HekimId { get; set; }
    public Hekim? Hekim { get; set; }
    public int IslemTuruId { get; set; }
    public IslemTuru? IslemTuru { get; set; }
    public DateOnly Tarih { get; set; }
    public TimeOnly BaslangicSaati { get; set; }
    public TimeOnly BitisSaati { get; set; }
    public int SureDk { get; set; }
    public decimal ToplamUcret { get; set; }
    public RandevuOnayDurumu Durum { get; set; } = RandevuOnayDurumu.OnayBekliyor;
    public string? HekimNotu { get; set; }
}
