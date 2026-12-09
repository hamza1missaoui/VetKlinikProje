namespace VetKlinik.Models.Varliklar;

public class HekimIslem
{
    public int Id { get; set; }
    public int HekimId { get; set; }
    public Hekim? Hekim { get; set; }
    public int IslemTuruId { get; set; }
    public IslemTuru? IslemTuru { get; set; }
}
