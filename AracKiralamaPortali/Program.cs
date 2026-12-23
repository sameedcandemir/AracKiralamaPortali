using System.Globalization;
using System.Text.Json.Serialization;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

// Formdan gelen sayılar her bilgisayarda aynı okunsun ("1200.50" Türkçe Windows'ta 120050 olmasın).
// Ekranda gösterilen para ve tarihler Yardimcilar/Bicim.cs ile Türkçe biçimlendirilir.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// Model bağlama hatalarını (ör. sayı alanına harf yazılması) Türkçe gösteriyoruz.
builder.Services.AddControllersWithViews(options =>
{
    var mesajlar = options.ModelBindingMessageProvider;
    mesajlar.SetValueMustBeANumberAccessor(alan => $"{alan} alanına bir sayı girin.");
    mesajlar.SetValueMustNotBeNullAccessor(alan => $"{alan} alanı boş bırakılamaz.");
    mesajlar.SetAttemptedValueIsInvalidAccessor((deger, alan) => $"\"{deger}\" değeri {alan} için geçerli değil.");
    mesajlar.SetMissingBindRequiredValueAccessor(alan => $"{alan} alanı zorunludur.");
    mesajlar.SetValueIsInvalidAccessor(deger => $"\"{deger}\" değeri geçerli değil.");
})
// API'de enum değerleri sayı yerine ad olarak görünsün: "Durum": "Musait"
.AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// API hata cevapları standart ProblemDetails biçiminde; doğrulama hatalarının başlığı Türkçe.
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = baglam =>
    {
        if (baglam.ProblemDetails.Status == 400)
        {
            baglam.ProblemDetails.Title = "Gönderilen bilgilerde hata var.";
        }
    };
});

// Swagger: API'yi tarayıcıdan denemek için /swagger sayfası.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Araç Kiralama Portalı API",
        Version = "v1",
        Description = "Araçlar için tam CRUD. Okuma herkese açık; ekleme, güncelleme ve silme için sitede Admin olarak giriş yapılmalıdır."
    });

    // Controller'daki /// açıklamaları Swagger'da gösterilir.
    var xmlDosyasi = Path.Combine(AppContext.BaseDirectory, "AracKiralamaPortali.xml");
    options.IncludeXmlComments(xmlDosyasi);
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("'DefaultConnection' bağlantı dizesi bulunamadı. README'deki user-secrets adımına bakın.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddIdentity<Kullanici, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<TurkceIdentityHatalari>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.AccessDeniedPath = "/Hesap/ErisimEngellendi";

    // API isteklerinde giriş sayfasına yönlendirmek yerine 401/403 JSON cevabı dönüyoruz.
    options.Events.OnRedirectToLogin = baglam =>
        ApiIsteginiCevapla(baglam.HttpContext, 401, "Giriş yapmanız gerekiyor.") ?? YonlendirVeBitir(baglam.Response, baglam.RedirectUri);
    options.Events.OnRedirectToAccessDenied = baglam =>
        ApiIsteginiCevapla(baglam.HttpContext, 403, "Bu işlem için yetkiniz yok.") ?? YonlendirVeBitir(baglam.Response, baglam.RedirectUri);
});

var app = builder.Build();

await AdminOlusturucu.OlusturAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Hata");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 404 gibi durumlarda tarayıcının boş hata ekranı yerine kendi sayfamızı göster.
// API adreslerinde (/api) HTML sayfası değil, JSON hata cevabı dönülür.
app.UseWhen(
    baglam => !baglam.Request.Path.StartsWithSegments("/api"),
    dal => dal.UseStatusCodePagesWithReExecute("/Home/Durum/{0}"));
app.UseWhen(
    baglam => baglam.Request.Path.StartsWithSegments("/api"),
    dal => dal.UseStatusCodePages());

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Araç Kiralama API v1");
    options.DocumentTitle = "Araç Kiralama API";
});

// Çalışırken yüklenen araç fotoğrafları (wwwroot/uploads) için gerekli;
// MapStaticAssets yalnızca derleme anında var olan dosyaları sunar.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapControllers();

app.Run();

// /api ile başlayan isteğe JSON hata cevabı yazar; başka adreslerde null döner (normal yönlendirme yapılır).
static Task? ApiIsteginiCevapla(HttpContext baglam, int durumKodu, string baslik)
{
    if (!baglam.Request.Path.StartsWithSegments("/api"))
    {
        return null;
    }

    baglam.Response.StatusCode = durumKodu;
    var hata = new ProblemDetails { Status = durumKodu, Title = baslik };
    return baglam.Response.WriteAsJsonAsync(hata, (System.Text.Json.JsonSerializerOptions?)null, "application/problem+json");
}

static Task YonlendirVeBitir(HttpResponse cevap, string adres)
{
    cevap.Redirect(adres);
    return Task.CompletedTask;
}
