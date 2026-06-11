namespace EmlakIlanSitesi.Models;

public class IlanResim
{
    public int Id { get; set; }
    public string Yol { get; set; }
    public int IlanId { get; set; }
    public Ilan? Ilan { get; set; }
}
