namespace VetKlinik.Models.Varliklar;

public class CalismaTakvimi
{
    public int Id { get; set; }
    public int HekimId { get; set; }
    public Hekim? Hekim { get; set; }
    public DayOfWeek HaftaninGunu { get; set; }
    public TimeOnly BaslangicSaati { get; set; }
    public TimeOnly BitisSaati { get; set; }
}
