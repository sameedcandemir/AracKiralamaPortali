using AracKiralamaPortali.Models;
using AracKiralamaPortali.Yardimcilar;

namespace AracKiralamaPortali.Dto;

/// <summary>API'nin döndürdüğü araç bilgisi (okuma).</summary>
public class AracDto
{
    public int Id { get; set; }
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    public int Yil { get; set; }
    public string Plaka { get; set; } = "";
    public string YakitTuru { get; set; } = "";
    public string Vites { get; set; } = "";
    public decimal GunlukUcret { get; set; }
    public AracDurumu Durum { get; set; }

    /// <summary>Durumun ekranda görünen adı, ör. "Bakımda".</summary>
    public string DurumAdi { get; set; } = "";

    public int KategoriId { get; set; }
    public string KategoriAdi { get; set; } = "";
    public int SubeId { get; set; }
    public string SubeAdi { get; set; } = "";
    public string? FotografYolu { get; set; }

    // Veritabanı nesnesini DTO'ya çevirir (AutoMapper yerine elle, satır satır).
    public static AracDto Olustur(Arac arac)
    {
        return new AracDto
        {
            Id = arac.Id,
            Marka = arac.Marka,
            Model = arac.Model,
            Yil = arac.Yil,
            Plaka = arac.Plaka,
            YakitTuru = arac.YakitTuru,
            Vites = arac.Vites,
            GunlukUcret = arac.GunlukUcret,
            Durum = arac.Durum,
            DurumAdi = Bicim.Ad(arac.Durum),
            KategoriId = arac.KategoriId ?? 0,
            KategoriAdi = arac.Kategori?.Ad ?? "",
            SubeId = arac.SubeId ?? 0,
            SubeAdi = arac.Sube?.Ad ?? "",
            FotografYolu = arac.FotografYolu
        };
    }
}
