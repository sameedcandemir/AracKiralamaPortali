using System.ComponentModel.DataAnnotations;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Dto;

/// <summary>API ile araç eklerken veya güncellerken gönderilen bilgiler (yazma).</summary>
public class AracKaydetDto
{
    [Required(ErrorMessage = "Marka zorunludur.")]
    [StringLength(50, ErrorMessage = "Marka en fazla 50 karakter olabilir.")]
    public string Marka { get; set; } = "";

    [Required(ErrorMessage = "Model zorunludur.")]
    [StringLength(50, ErrorMessage = "Model en fazla 50 karakter olabilir.")]
    public string Model { get; set; } = "";

    [Range(1990, 2100, ErrorMessage = "Yıl 1990 ile 2100 arasında olmalıdır.")]
    public int Yil { get; set; }

    [Required(ErrorMessage = "Plaka zorunludur.")]
    [StringLength(15, ErrorMessage = "Plaka en fazla 15 karakter olabilir.")]
    public string Plaka { get; set; } = "";

    [Required(ErrorMessage = "Yakıt türü zorunludur.")]
    [AllowedValues("Benzin", "Dizel", "Hibrit", "Elektrik", "LPG",
        ErrorMessage = "Yakıt türü Benzin, Dizel, Hibrit, Elektrik veya LPG olmalıdır.")]
    public string YakitTuru { get; set; } = "";

    [Required(ErrorMessage = "Vites zorunludur.")]
    [AllowedValues("Manuel", "Otomatik", ErrorMessage = "Vites Manuel veya Otomatik olmalıdır.")]
    public string Vites { get; set; } = "";

    [Range(1, 1000000, ErrorMessage = "Günlük ücret 1 ile 1.000.000 arasında olmalıdır.")]
    public decimal GunlukUcret { get; set; }

    [EnumDataType(typeof(AracDurumu), ErrorMessage = "Durum Musait, Kirada veya Bakimda olmalıdır.")]
    public AracDurumu Durum { get; set; } = AracDurumu.Musait;

    [Required(ErrorMessage = "Kategori zorunludur.")]
    public int? KategoriId { get; set; }

    [Required(ErrorMessage = "Şube zorunludur.")]
    public int? SubeId { get; set; }
}
