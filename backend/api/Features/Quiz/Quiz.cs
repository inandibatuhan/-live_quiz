using live_quiz.Common;

namespace live_quiz.Features.Quiz;

/// <summary>Bir kullanicinin hazirladigi quiz. Kullanici 1 -- N Quiz, Quiz 1 -- N Soru.</summary>
public class Quiz : TemelEntity
{
    public Guid KullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }

    /// <summary>Dosya tablosu sonraki haftalarda gelecek; simdilik bos ve FK yok.</summary>
    public Guid? KapakGorselId { get; set; }

    public PuanlamaTuru VarsayilanPuanlamaTuru { get; set; } = PuanlamaTuru.Statik;
    public int VarsayilanSureSaniye { get; set; } = 20;

    /// <summary>Soft delete: dolu ise quiz silinmis sayilir.</summary>
    public DateTime? SilinmeTarihi { get; set; }

    // Not: "Soru" adinda hem klasor (namespace) hem sinif oldugu icin Soru.Soru yaziyoruz.
    public List<Soru.Soru> Sorular { get; set; } = [];
}
