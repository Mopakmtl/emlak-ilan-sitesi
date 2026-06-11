namespace EmlakIlanSitesi.Models;

public class Ilan
{
    public int Id { get; set; }
    public string Baslik { get; set; }
    public decimal Fiyat { get; set; }
    public int Metrekare { get; set; }
    public int OdaSayisi { get; set; }
    public string Sehir { get; set; }
    public string Tip { get; set; }
    public string? Aciklama { get; set; }
    public int KullaniciId { get; set; }
    public DateTime YayinTarihi { get; set; }
    public Kullanici? Kullanici { get; set; }
    public ICollection<IlanResim>? IlanResimler { get; set; }
}
