using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Yardimcilar;

// Ekranda gösterilen para, tarih ve durum metinlerini tek yerden biçimlendirir.
public static class Bicim
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    // 1200 -> "1.200 ₺", 1999.5 -> "1.999,50 ₺" (kuruş varsa gösterilir, yuvarlanmaz)
    public static string Para(decimal tutar)
    {
        var bicim = tutar % 1 == 0 ? "N0" : "N2";
        return tutar.ToString(bicim, Turkce) + " ₺";
    }

    // 2026-12-23 -> "23.12.2026"
    public static string Tarih(DateOnly tarih)
    {
        return tarih.ToString("dd.MM.yyyy", Turkce);
    }

    // Enum değerinin [Display(Name = "...")] adını verir: AracDurumu.Bakimda -> "Bakımda"
    public static string Ad(Enum deger)
    {
        var alan = deger.GetType().GetField(deger.ToString());
        return alan?.GetCustomAttribute<DisplayAttribute>()?.Name ?? deger.ToString();
    }

    // Durum rozetinin rengi (site.css'teki rozet sınıfları)
    public static string Rozet(AracDurumu durum)
    {
        return durum switch
        {
            AracDurumu.Musait => "rozet rozet-yesil",
            AracDurumu.Kirada => "rozet rozet-mavi",
            _ => "rozet rozet-sari"
        };
    }

    public static string Rozet(RezervasyonDurumu durum)
    {
        return durum switch
        {
            RezervasyonDurumu.Beklemede => "rozet rozet-sari",
            RezervasyonDurumu.Onaylandi => "rozet rozet-yesil",
            RezervasyonDurumu.Iptal => "rozet rozet-kirmizi",
            _ => "rozet rozet-gri"
        };
    }
}
