using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Controllers;

public class HomeController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        // Ana sayfada "Filomuzdan seçmeler": bakımda olmayan en üst segment 3 araç
        var oneCikanlar = await context.Araclar
            .Include(a => a.Kategori)
            .Include(a => a.Sube)
            .Where(a => a.Durum != AracDurumu.Bakimda)
            .OrderByDescending(a => a.GunlukUcret)
            .Take(3)
            .ToListAsync();

        return View(oneCikanlar);
    }

    public IActionResult Gizlilik()
    {
        return View();
    }

    // Beklenmeyen bir hata olduğunda (500) buraya yönlendirilir.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Hata()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // 404 gibi durum kodlarında gösterilir; kod adresten gelir (/Home/Durum/404).
    public IActionResult Durum(int id)
    {
        ViewData["Kod"] = id;
        return View();
    }
}
