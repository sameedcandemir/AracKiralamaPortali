namespace AracKiralamaPortali.Models;

// Yönetim paneli özet ekranında gösterilen sayılar ve listeler.
public class OzetViewModel
{
    public int AracSayisi { get; set; }
    public int MusaitArac { get; set; }
    public int KiradaArac { get; set; }
    public int BakimdaArac { get; set; }
    public int KategoriSayisi { get; set; }
    public int SubeSayisi { get; set; }

    public int BekleyenRezervasyon { get; set; }
    public int AktifKiralama { get; set; }
    public decimal BuAyGelir { get; set; }
    public decimal BuYilBakimMaliyeti { get; set; }

    public List<Rezervasyon> SonRezervasyonlar { get; set; } = new();
    public List<Rezervasyon> YaklasanTeslimler { get; set; } = new();
}
