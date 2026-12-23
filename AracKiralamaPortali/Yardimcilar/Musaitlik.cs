using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Yardimcilar;

// Bir aracın belirli tarihlerde kiralanabilir olup olmadığına karar veren kurallar.
public static class Musaitlik
{
    // Tarih aralıkları [başlangıç, bitiş) gibi düşünülür: bitiş günü aracın iade edildiği gündür,
    // o gün başka bir müşteri aynı aracı alabilir. Örnek: 10–12 ile 12–15 çakışmaz, 10–12 ile 11–13 çakışır.
    public static bool Cakisiyor(DateOnly baslangic1, DateOnly bitis1, DateOnly baslangic2, DateOnly bitis2)
    {
        return baslangic1 < bitis2 && baslangic2 < bitis1;
    }

    // Aracı meşgul eden rezervasyonlar: bekleyen veya onaylanmış olanlar (iptal ve tamamlananlar saymaz).
    public static bool AraciMesgulEder(RezervasyonDurumu durum)
    {
        return durum == RezervasyonDurumu.Beklemede || durum == RezervasyonDurumu.Onaylandi;
    }

    // Veritabanı sorgusu: verilen tarihlerde müsait olan araçlar.
    // EF Core bu ifadeyi SQL'e çevirir (NOT EXISTS ile), araçlar belleğe tek tek alınmaz.
    public static IQueryable<Arac> MusaitOlanlar(IQueryable<Arac> araclar, DateOnly baslangic, DateOnly bitis)
    {
        return araclar.Where(a =>
            a.Durum != AracDurumu.Bakimda &&
            !a.Rezervasyonlar.Any(r =>
                (r.Durum == RezervasyonDurumu.Beklemede || r.Durum == RezervasyonDurumu.Onaylandi) &&
                r.BaslangicTarihi < bitis && baslangic < r.BitisTarihi));
    }

    // Tarih seçimini kontrol eder; sorun varsa Türkçe mesaj döndürür, yoksa null.
    public static string? TarihHatasi(DateOnly baslangic, DateOnly bitis, DateOnly bugun)
    {
        if (baslangic < bugun)
        {
            return "Alış tarihi bugünden önce olamaz.";
        }

        if (bitis <= baslangic)
        {
            return "İade tarihi alış tarihinden sonra olmalıdır.";
        }

        if (bitis.DayNumber - baslangic.DayNumber > 90)
        {
            return "En fazla 90 günlük kiralama yapılabilir.";
        }

        return null;
    }
}
