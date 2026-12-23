namespace AracKiralamaPortali.Models;

// Filo (araç listesi) sayfasındaki filtre formunun değerleri; adres çubuğundan (?kategoriId=1...) gelir.
public class FiloFiltre
{
    public int? KategoriId { get; set; }
    public int? SubeId { get; set; }
    public decimal? EnAzUcret { get; set; }
    public decimal? EnFazlaUcret { get; set; }
    public DateOnly? Baslangic { get; set; }
    public DateOnly? Bitis { get; set; }

    // "artan" (varsayılan), "azalan" veya "yeni"
    public string? Siralama { get; set; }
}
