using AracKiralamaPortali.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

[Authorize(Roles = "Admin")]
public class YonetimController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewData["KategoriSayisi"] = await context.Kategoriler.CountAsync();
        ViewData["SubeSayisi"] = await context.Subeler.CountAsync();
        ViewData["AracSayisi"] = await context.Araclar.CountAsync();
        return View();
    }
}
