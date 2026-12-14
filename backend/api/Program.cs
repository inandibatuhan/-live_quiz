using live_quiz.Common.Eposta;
using live_quiz.Data;
using live_quiz.Features.Asistan;
using live_quiz.Features.Klasor;
using live_quiz.Features.Canli;
using live_quiz.Features.Kullanici;
using live_quiz.Features.Not;
using live_quiz.Features.OrnekTablo;
using live_quiz.Features.Oturum;
using live_quiz.Features.Quiz;
using live_quiz.Features.Soru;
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
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(izinliKaynaklar).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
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

// Test projesinin WebApplicationFactory kullanabilmesi icin
public partial class Program;
