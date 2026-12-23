using AracKiralamaPortali.Models;
using AracKiralamaPortali.Yardimcilar;

namespace AracKiralamaPortali.Tests;

public class UcretTestleri
{
    [Theory]
    [InlineData("2026-12-10", "2026-12-13", 3)]
    [InlineData("2026-12-31", "2027-01-02", 2)] // yıl geçişi
    [InlineData("2027-02-27", "2027-03-01", 2)] // şubat sonu
    public void GunSayisi_IadeGunuSayilmaz(string baslangic, string bitis, int beklenen)
    {
        Assert.Equal(beklenen, Ucret.GunSayisi(DateOnly.Parse(baslangic), DateOnly.Parse(bitis)));
    }

    [Fact]
    public void Toplam_GunSayisiCarpiGunlukUcret()
    {
        var toplam = Ucret.Toplam(1200m, new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 13));
        Assert.Equal(3600m, toplam);
    }

    [Fact]
    public void Toplam_KurusluUcretiYuvarlamaz()
    {
        var toplam = Ucret.Toplam(1999.50m, new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 12));
        Assert.Equal(3999.00m, toplam);
    }
}

public class RezervasyonKurallariTestleri
{
    private static readonly DateOnly Bugun = new(2026, 12, 23);

    private static Rezervasyon Rezervasyon(RezervasyonDurumu durum, DateOnly baslangic) =>
        new() { Durum = durum, BaslangicTarihi = baslangic, BitisTarihi = baslangic.AddDays(3) };

    [Theory]
    [InlineData(RezervasyonDurumu.Beklemede, true)]
    [InlineData(RezervasyonDurumu.Onaylandi, true)]
    [InlineData(RezervasyonDurumu.Iptal, false)]
    [InlineData(RezervasyonDurumu.Tamamlandi, false)]
    public void MusteriIptalEdebilir_YarinBaslayanAktifRezervasyon(RezervasyonDurumu durum, bool beklenen)
    {
        Assert.Equal(beklenen, RezervasyonKurallari.MusteriIptalEdebilir(Rezervasyon(durum, Bugun.AddDays(1)), Bugun));
    }

    [Fact]
    public void MusteriIptalEdebilir_BugunBaslayaniIptalEdemez()
    {
        Assert.False(RezervasyonKurallari.MusteriIptalEdebilir(Rezervasyon(RezervasyonDurumu.Onaylandi, Bugun), Bugun));
    }
}

public class BicimTestleri
{
    [Theory]
    [InlineData(1200, "1.200 ₺")]
    [InlineData(1999.5, "1.999,50 ₺")]
    [InlineData(0, "0 ₺")]
    public void Para_TurkceBicimlendirir(decimal tutar, string beklenen)
    {
        Assert.Equal(beklenen, Bicim.Para(tutar));
    }

    [Fact]
    public void Tarih_GunAyYil()
    {
        Assert.Equal("05.01.2027", Bicim.Tarih(new DateOnly(2027, 1, 5)));
    }

    [Theory]
    [InlineData(AracDurumu.Bakimda, "Bakımda")]
    [InlineData(AracDurumu.Musait, "Müsait")]
    public void Ad_DisplayAdiniVerir(AracDurumu durum, string beklenen)
    {
        Assert.Equal(beklenen, Bicim.Ad(durum));
    }
}
