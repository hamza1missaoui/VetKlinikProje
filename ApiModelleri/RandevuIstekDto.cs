namespace VetKlinik.ApiModelleri;

public class RandevuIstekDto
{
    public int HastaHayvanId { get; set; }
    public int HekimId { get; set; }
    public int IslemTuruId { get; set; }
    public DateOnly Tarih { get; set; }
    public TimeOnly BaslangicSaati { get; set; }
}
