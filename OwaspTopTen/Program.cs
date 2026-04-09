using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 1. A09:2025 - Security Logging and Alerting Failures
// Loglama (Günlükleme) servislerinin eklenmesi.
// builder.Services.AddLogging();

builder.Host.UseSerilog((context, configuration) => configuration.ReadFrom.Configuration(context.Configuration));

// 2. A07:2025 - Authentication Failures & A01:2025 - Broken Access Control
// Kimlik doðrulama ve yetkilendirme servislerinin eklenmesi.
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

// 3. A02:2025 - Security Misconfiguration
// Güvenlik yapýlandýrmasý için gerekli servislerin eklenmesi.
// Hsts (HTTP Strict Transport Security) yapýlandýrmasý, yayýn ortamýnda güvenli yönlendirmeyi zorlar.
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

var app = builder.Build();
// 4.  A10:2025 - Mishandling of Exceptional Conditions
// Global hata/istisna iþleyicisi eklenmesi. Gerçek hata mesajlarýnýn (örneðin, stack trace) kullanýcýya gösterilmemesi saðlanýr.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = 500; // Internal Server Error
            context.Response.ContentType = "text/plain";
            // Gerçek hata mesajý yerine genel bir mesaj döndürülür.
            await context.Response.WriteAsync("An unexpected error occurred. Please try again later.");
        });
    });

    //app.UseExceptionHandler("/error"); // Hata durumunda yönlendirme yapýlacak bir endpoint tanýmlanabilir.

    // A02 & A04 aktivasyonu
    app.UseHsts(); // HSTS'yi etkinleþtirir.
}

// 5. A04:2025 - Cryptographic Failures
// Tüm HTTP isteklerinin HTTPS üzerinden yapýlmasýný zorunlu kýlmak için yönlendirme eklenmesi.
app.UseHttpsRedirection();

// 6. A02:2025 - Security Misconfiguration & A05:2025 - Injection
app.Use(async (context, next) =>
{
    // CSP (Content Security Policy) baþlýklarýnýn eklenmesi. Bu, XSS saldýrýlarýný önlemeye yardýmcý olur.
    // XSS: Saldýrganýn kötü amaçlý kodu (örneðin, JavaScript) kullanýcý tarayýcýsýnda çalýþtýrmasýný engeller.
    // default-src 'self': Her içerik sadece bulunduðu kaynaktan (ayný origin) yüklenebilir. Harici kaynaklardan içerik yüklenmesine izin verilmez.
    context.Response.Headers.Append("Content-Security-Policy", "default-src 'self';");

    // X-Frame-Options baþlýðýnýn eklenmesi. Bu, clickjacking saldýrýlarýný önlemeye yardýmcý olur.
    context.Response.Headers.Append("X-Frame-Options", "DENY"); // Sayfanýn hiçbir þekilde iframe içinde yüklenmesine izin verilmez.

    // X-Content-Type-Options baþlýðýnýn eklenmesi. Bu, MIME (Multipurpose Internet Mail Extensions, Örn: *.css, *.js) türü karýþtýrma saldýrýlarýný önlemeye yardýmcý olur. Kýsacasý dosyanýn içindeki kodlarý okumayý (sniffing) engeller. Bu sayede uzantý ile içeriðin türü uyuþmazsa bile, tarayýcý dosyayý uzantýsýna göre deðil, belirtilen türde (örneðin, text/css) iþleyecektir.
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");

    // Referrer-Policy baþlýðýnýn eklenmesi. Bu, referer bilgisinin (örneðin, hangi sayfadan gelindiði) paylaþýmýný kontrol eder. Bu sayede hassas bilgilerin (örneðin, URL parametreleri) üçüncü taraflara sýzmasýný engeller.
    // strict-origin-when-cross-origin: Ayný origin içindeki isteklerde referer bilgisinin tamamýný gönderir. Farklý origin içindeki isteklerde ise sadece origin bilgisini gönderir. Böylece hassas bilgilerin (örneðin, URL parametreleri) üçüncü taraflara sýzmasýný engeller.
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");

    await next(); // Sonraki middleware'e geçilir.
});

// Yönlendirme
app.UseRouting();

// Kimlik doðrulama ve yetkilendirme middleware'lerinin  aktifleþtirilmesi. Bu, A01 ve A07 için gereklidir. (Sýralama zorunludur, özellikle Routing sonrasý gelmelidir.)
app.UseAuthentication();
app.UseAuthorization();


// Haritalar
app.MapGet("/", () => "Hello World!");

app.Run();
