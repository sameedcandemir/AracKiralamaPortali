using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Yardimcilar;

public static class RezervasyonKurallari
{
    // Müşteri, bekleyen veya onaylı rezervasyonunu alış gününden önce iptal edebilir.
    public static bool MusteriIptalEdebilir(Rezervasyon rezervasyon, DateOnly bugun)
    {
        var aktif = rezervasyon.Durum == RezervasyonDurumu.Beklemede || rezervasyon.Durum == RezervasyonDurumu.Onaylandi;
        return aktif && rezervasyon.BaslangicTarihi > bugun;
    }
}
