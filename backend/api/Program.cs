using live_quiz.Data;
using live_quiz.Features.Kullanici;
using live_quiz.Features.OrnekTablo;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Kisisel ayarlar (ornegin kendi DB sifreniz) icin: appsettings.Local.json (git'e eklenmez)
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

// React gelistirme sunucusunun (Vite) API'ye erisebilmesi icin
var izinliKaynaklar = builder.Configuration.GetSection("Cors:Kaynaklar").Get<string[]>()
                      ?? ["http://localhost:5173"];
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(izinliKaynaklar).AllowAnyHeader().AllowAnyMethod()));

// ---- Feature kayitlari: her feature icin BIR satir ekleyin ----
builder.Services.AddKullaniciFeature();
builder.Services.AddOrnekTabloFeature();
// builder.Services.AddQuizFeature();   // ornek: yeni feature'lar buraya

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors();
app.MapControllers();

app.Run();

// Test projesinin WebApplicationFactory kullanabilmesi icin
public partial class Program;
