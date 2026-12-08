# 1. Hafta Görev Rehberi (Adım Adım Nasıl Kod Yazılır?)

> **Bu dokümanın amacı:** 1. haftada her öğrencinin kendisine verilen **1 adet veritabanı tablosunu** oluşturması, bu tabloya **kayıt ekleme, listeleme, güncelleme ve silme (CRUD)** yapan API uç noktalarını hazırlaması ve testlerini yazmasıdır.
> 
> 💡 **HAZIR ŞABLON PROJEDE MEVCUTTUR:**
> Sıfırdan yazmak yerine doğrudan projede hazır ve eksiksiz çalışan şu şablonları kopyalayıp kendi tablonuzun adıyla değiştirebilirsiniz:
> - **Backend CRUD Şablonu:** `backend/api/Features/OrnekTablo/`
> - **Birim Test Şablonu:** `backend/tests/Features/OrnekTablo/`
> - **Frontend React CRUD Ekranı:** `frontend/src/features/ornekTablo/` (Tarayıcınızda: `http://localhost:5173/ornek-tablo`)

---

## 🛠️ Adım Adım Yapılacaklar (Örnek: "Quiz" Tablosu)

Farz edelim ki size **Quiz** tablosu verildi. Sırasıyla şu adımları yapacaksınız:

### 1. Dal Açın (Git)
Terminalde projenin olduğu yerde:
```bash
git checkout dev
git pull origin dev
git checkout -b ozellik/quiz-tablosu
```

---

### 2. Klasörünüzü Oluşturun
`backend/api/Features/` klasörünün içine gidin ve tablonuzun adıyla bir klasör açın:
- `backend/api/Features/Quiz/`
- Bu klasörün içine bir de `Dtos` adında alt klasör açın (`Features/Quiz/Dtos/`).

---

### 3. Entity (Tablo Varlığı) Dosyasını Yazın
`backend/api/Features/Quiz/Quiz.cs` dosyasını oluşturun:
```csharp
using live_quiz.Common;

namespace live_quiz.Features.Quiz;

// TemelEntity sayesinde Id, OlusturulmaTarihi otomatik gelir
public class Quiz : TemelEntity
{
    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
}
```

---

### 4. Tablo Ayarlarını (Configuration) Yazın
`backend/api/Features/Quiz/QuizConfiguration.cs` dosyasını oluşturun:
```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Quiz;

public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("Quizler"); // Veritabanındaki tablo adı
        builder.HasKey(q => q.Id);

        builder.Property(q => q.Baslik).IsRequired().HasMaxLength(200);
        builder.Property(q => q.Aciklama).HasMaxLength(1000);
    }
}
```
*(Not: `AppDbContext.cs` dosyasına bir şey yazmanıza gerek yoktur, bu ayarı otomatik bulur).*

---

### 5. Migration ile Veritabanına Yansıtın
Terminalde şu komutları çalıştırın:
```bash
# 1. Migration oluştur:
dotnet ef migrations add QuizTablosuEklendi --project backend/api

# 2. Veritabanına uygula:
dotnet ef database update --project backend/api
```
*(Eğer "Done." yazısını gördüyseniz tablonuz PostgreSQL içinde başarıyla oluşmuştur).*

---

### 6. DTO Dosyalarını Yazın
Kullanıcıdan veri alırken ve dönerken kullanacağımız modeller:

`backend/api/Features/Quiz/Dtos/QuizEkleDto.cs`:
```csharp
using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Quiz.Dtos;

public class QuizEkleDto
{
    [Required(ErrorMessage = "Quiz başlığı zorunludur.")]
    [StringLength(200)]
    public string Baslik { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Aciklama { get; set; }
}
```

`backend/api/Features/Quiz/Dtos/QuizDto.cs`:
```csharp
namespace live_quiz.Features.Quiz.Dtos;

public record QuizDto(Guid Id, string Baslik, string? Aciklama, DateTime OlusturulmaTarihi);
```

---

### 7. Repository (Veritabanı Katmanı)
`backend/api/Features/Quiz/IQuizRepository.cs`:
```csharp
namespace live_quiz.Features.Quiz;

public interface IQuizRepository
{
    Task EkleAsync(Quiz quiz);
    Task<List<Quiz>> ListeleAsync();
}
```

`backend/api/Features/Quiz/QuizRepository.cs`:
```csharp
using live_quiz.Data;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Quiz;

public class QuizRepository(AppDbContext db) : IQuizRepository
{
    public async Task EkleAsync(Quiz quiz)
    {
        db.Set<Quiz>().Add(quiz);
        await db.SaveChangesAsync();
    }

    public Task<List<Quiz>> ListeleAsync()
    {
        return db.Set<Quiz>().OrderByDescending(q => q.OlusturulmaTarihi).ToListAsync();
    }
}
```

---

### 8. Servis (İş Mantığı Katmanı)
`backend/api/Features/Quiz/IQuizServis.cs`:
```csharp
using live_quiz.Features.Quiz.Dtos;

namespace live_quiz.Features.Quiz;

public interface IQuizServis
{
    Task<QuizDto> EkleAsync(QuizEkleDto dto);
    Task<List<QuizDto>> ListeleAsync();
}
```

`backend/api/Features/Quiz/QuizServis.cs`:
```csharp
using live_quiz.Features.Quiz.Dtos;

namespace live_quiz.Features.Quiz;

public class QuizServis(IQuizRepository repo) : IQuizServis
{
    public async Task<QuizDto> EkleAsync(QuizEkleDto dto)
    {
        var quiz = new Quiz
        {
            Baslik = dto.Baslik.Trim(),
            Aciklama = dto.Aciklama?.Trim()
        };

        await repo.EkleAsync(quiz);

        return new QuizDto(quiz.Id, quiz.Baslik, quiz.Aciklama, quiz.OlusturulmaTarihi);
    }

    public async Task<List<QuizDto>> ListeleAsync()
    {
        var liste = await repo.ListeleAsync();
        return liste.Select(q => new QuizDto(q.Id, q.Baslik, q.Aciklama, q.OlusturulmaTarihi)).ToList();
    }
}
```

---

### 9. Controller (API Uç Noktası)
`backend/api/Features/Quiz/QuizController.cs`:
```csharp
using live_quiz.Features.Quiz.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Quiz;

[ApiController]
[Route("api/quizler")]
public class QuizController(IQuizServis servis) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Ekle([FromBody] QuizEkleDto dto)
    {
        var sonuc = await servis.EkleAsync(dto);
        return StatusCode(StatusCodes.Status201Created, sonuc);
    }

    [HttpGet]
    public async Task<IActionResult> Listele()
    {
        var liste = await servis.ListeleAsync();
        return Ok(liste);
    }
}
```

---

### 10. Bağımlılıkları Kaydetme (Dependency Injection)
`backend/api/Features/Quiz/QuizFeatureExtensions.cs`:
```csharp
namespace live_quiz.Features.Quiz;

public static class QuizFeatureExtensions
{
    public static IServiceCollection AddQuizFeature(this IServiceCollection services)
    {
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<IQuizServis, QuizServis>();
        return services;
    }
}
```

Ardından **`backend/api/Program.cs`** dosyasını açıp sadece şu tek satırı ekleyin:
```csharp
builder.Services.AddQuizFeature();
```

---

### 11. Birim Test Yazın (Zorunlu)
`backend/tests/Features/Quiz/QuizServisTests.cs` dosyasını oluşturun:
```csharp
using live_quiz.Features.Quiz;
using live_quiz.Features.Quiz.Dtos;
using Moq;
using Xunit;

namespace live_quiz.Tests.Features.Quiz;

public class QuizServisTests
{
    private readonly Mock<IQuizRepository> _repo = new();
    private readonly QuizServis _servis;

    public QuizServisTests()
    {
        _servis = new QuizServis(_repo.Object);
    }

    [Fact]
    public async Task Ekle_GecerliVeri_KaydederVeDtoDoner()
    {
        // 1. Hazırlık (Arrange)
        var dto = new QuizEkleDto { Baslik = "Matematik Quiz" };

        // 2. Çalıştırma (Act)
        var sonuc = await _servis.EkleAsync(dto);

        // 3. Doğrulama (Assert)
        Assert.NotNull(sonuc);
        Assert.Equal("Matematik Quiz", sonuc.Baslik);
        _repo.Verify(r => r.EkleAsync(It.IsAny<live_quiz.Features.Quiz.Quiz>()), Times.Once);
    }

    [Fact]
    public async Task Listele_KayitlarVarsa_ListeyiDoner()
    {
        // 1. Hazırlık (Arrange)
        _repo.Setup(r => r.ListeleAsync()).ReturnsAsync(new List<live_quiz.Features.Quiz.Quiz>
        {
            new() { Baslik = "Test 1" },
            new() { Baslik = "Test 2" }
        });

        // 2. Çalıştırma (Act)
        var sonuc = await _servis.ListeleAsync();

        // 3. Doğrulama (Assert)
        Assert.Equal(2, sonuc.Count);
    }
}
```

Terminalde testleri çalıştırın:
```bash
dotnet test backend/live_quiz.sln
```
*(Yeşil geçtiğini görün).*

---

### 12. Swagger'da Test Edin ve PR Açın
API'yi başlatın:
```bash
dotnet run --project backend/api --launch-profile http
```
1. Tarayıcıda **http://localhost:5249/swagger** adresine gidin.
2. Yazdığınız `POST /api/quizler` ve `GET /api/quizler` uç noktalarını deneyin.
3. Çalıştığına emin olduktan sonra:
   ```bash
   git add .
   git commit -m "feat: quiz tablosu ve ekle-listele api"
   git push -u origin ozellik/quiz-tablosu
   ```
4. GitHub'a gidip **`dev`** dalına doğru Pull Request açın!
