using System.ComponentModel.DataAnnotations;

namespace AracKiralamaPortali.Models;

// Rezervasyon formu. Kullanıcı, alış şubesi ve ücret formdan alınmaz; sunucuda belirlenir.
public class RezervasyonViewModel
{
    public int AracId { get; set; }

    [Required(ErrorMessage = "Alış tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Alış Tarihi")]
    public DateOnly? BaslangicTarihi { get; set; }

    [Required(ErrorMessage = "İade tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "İade Tarihi")]
    public DateOnly? BitisTarihi { get; set; }

    [Required(ErrorMessage = "İade şubesi seçin.")]
    [Display(Name = "İade Şubesi")]
    public int? IadeSubeId { get; set; }
}
