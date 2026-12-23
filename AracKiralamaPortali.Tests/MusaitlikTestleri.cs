using AracKiralamaPortali.Models;
using AracKiralamaPortali.Yardimcilar;

namespace AracKiralamaPortali.Tests;

public class MusaitlikTestleri
{
    private static DateOnly T(string tarih) => DateOnly.Parse(tarih);

    [Theory]
    [InlineData("2026-12-10", "2026-12-12", "2026-12-11", "2026-12-13", true)]  // kısmen üst üste
    [InlineData("2026-12-10", "2026-12-20", "2026-12-12", "2026-12-14", true)]  // biri diğerinin içinde
    [InlineData("2026-12-10", "2026-12-12", "2026-12-12", "2026-12-15", false)] // iade günü yeni alış günü olabilir
    [InlineData("2026-12-10", "2026-12-12", "2026-12-05", "2026-12-10", false)] // biri bitince diğeri başlıyor
    [InlineData("2026-12-10", "2026-12-12", "2026-12-20", "2026-12-25", false)] // tamamen ayrı
    public void Cakisiyor_TarihAraliklariniDogruKarsilastirir(string b1, string s1, string b2, string s2, bool beklenen)
    {
        Assert.Equal(beklenen, Musaitlik.Cakisiyor(T(b1), T(s1), T(b2), T(s2)));
        // Sıra fark etmemeli
        Assert.Equal(beklenen, Musaitlik.Cakisiyor(T(b2), T(s2), T(b1), T(s1)));
    }

    [Theory]
    [InlineData(RezervasyonDurumu.Beklemede, true)]
    [InlineData(RezervasyonDurumu.Onaylandi, true)]
    [InlineData(RezervasyonDurumu.Iptal, false)]
    [InlineData(RezervasyonDurumu.Tamamlandi, false)]
    public void AraciMesgulEder_YalnizcaBekleyenVeOnayli(RezervasyonDurumu durum, bool beklenen)
    {
        Assert.Equal(beklenen, Musaitlik.AraciMesgulEder(durum));
    }

    [Fact]
    public void TarihHatasi_GecerliAraliktaNullDoner()
    {
        Assert.Null(Musaitlik.TarihHatasi(T("2026-12-24"), T("2026-12-27"), T("2026-12-23")));
    }

    [Fact]
    public void TarihHatasi_GecmisAlisTarihiniReddeder()
    {
        Assert.Equal("Alış tarihi bugünden önce olamaz.", Musaitlik.TarihHatasi(T("2026-12-20"), T("2026-12-25"), T("2026-12-23")));
    }

    [Theory]
    [InlineData("2026-12-25", "2026-12-25")] // aynı gün
    [InlineData("2026-12-25", "2026-12-24")] // iade alıştan önce
    public void TarihHatasi_IadeAlistanSonraOlmali(string baslangic, string bitis)
    {
        Assert.Equal("İade tarihi alış tarihinden sonra olmalıdır.", Musaitlik.TarihHatasi(T(baslangic), T(bitis), T("2026-12-23")));
    }

    [Fact]
    public void TarihHatasi_DoksanGundenUzunKiralamayiReddeder()
    {
        Assert.Null(Musaitlik.TarihHatasi(T("2026-12-24"), T("2027-03-24"), T("2026-12-23")));    // tam 90 gün: izinli
        Assert.NotNull(Musaitlik.TarihHatasi(T("2026-12-24"), T("2027-03-25"), T("2026-12-23"))); // 91 gün: reddedilir
    }
}
