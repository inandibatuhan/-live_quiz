using live_quiz.Common.Eposta;
using live_quiz.Data;
using live_quiz.Features.Asistan;
using live_quiz.Features.Klasor;
using live_quiz.Features.Canli;
using live_quiz.Features.Kullanici;
using live_quiz.Features.Not;
using live_quiz.Features.OrnekTablo;
using live_quiz.Features.Oturum;
using live_quiz.Features.Oyun;
using live_quiz.Features.Quiz;
using live_quiz.Features.Soru;
using System.Net;
using System.Net.Sockets;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Kisisel ayarlar (ornegin kendi DB sifreniz) icin: appsettings.Local.json (git'e eklenmez)
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Enum'lar JSON'da sayi yerine metin olarak gidip gelir ("Statik", "CoktanSecmeli")
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

// React gelistirme sunucusunun (Vite) API'ye erisebilmesi icin
var izinliKaynaklar = builder.Configuration.GetSection("Cors:Kaynaklar").Get<string[]>()
                      ?? ["http://localhost:5173", "http://127.0.0.1:5173"];
// Gelistirmede ayni Wi-Fi'daki adresler de (ornegin http://192.168.1.42:5173) izinli:
// bilgisayari IP adresiyle acinca telefon da QR kodla katilabilsin diye.
var gelistirme = builder.Environment.IsDevelopment();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.SetIsOriginAllowed(kaynak => izinliKaynaklar.Contains(kaynak) || (gelistirme && YerelAgAdresiMi(kaynak)))
        .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
// AllowCredentials: SignalR baglantisi (negotiate) cerez/kimlik bilgisiyle gelir

// ---- Feature kayitlari: her feature icin BIR satir ekleyin ----
// Sifre sifirlama kodu gibi e-postalar (ayarlar: appsettings "Eposta" bolumu)
builder.Services.AddEposta(builder.Configuration);

builder.Services.AddKullaniciFeature();
builder.Services.AddOrnekTabloFeature();
builder.Services.AddQuizFeature();
builder.Services.AddSoruFeature();
builder.Services.AddNotFeature();
builder.Services.AddOturumFeature();
builder.Services.AddOyunFeature();
builder.Services.AddCanliFeature();
builder.Services.AddKlasorFeature();
// Yapay zeka asistani (Claude). Anahtar: appsettings.Local.json "Asistan:ApiKey" veya ANTHROPIC_API_KEY
builder.Services.AddAsistanFeature();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors();
app.MapControllers();
app.MapCanliFeature();

app.Run();

// 192.168.x.x, 10.x.x.x, 172.16-31.x.x: ev/okul Wi-Fi'inin yerel adresleri (internetten gelinemez)
static bool YerelAgAdresiMi(string kaynak)
{
    if (!Uri.TryCreate(kaynak, UriKind.Absolute, out var adres)
        || !IPAddress.TryParse(adres.Host, out var ip)
        || ip.AddressFamily != AddressFamily.InterNetwork)
        return false;
    var b = ip.GetAddressBytes();
    return b[0] == 10 || (b[0] == 172 && b[1] >= 16 && b[1] <= 31) || (b[0] == 192 && b[1] == 168);
}

// Test projesinin WebApplicationFactory kullanabilmesi icin
public partial class Program;
