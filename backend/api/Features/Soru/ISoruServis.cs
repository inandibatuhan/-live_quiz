using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Soru;

public interface ISoruServis
{
    Task<SoruSonucu> EkleAsync(Guid quizId, SoruEkleDto dto);

    /// <summary>Quiz yoksa null doner.</summary>
    Task<List<SoruDto>?> ListeleAsync(Guid quizId);

    /// <summary>Metin, sure, puan ve secenekleri (dogru cevap dahil) gunceller.</summary>
    Task<SoruSonucu> GuncelleAsync(Guid quizId, Guid soruId, SoruEkleDto dto);

    /// <summary>Soft delete. Soru yoksa false.</summary>
    Task<bool> SilAsync(Guid quizId, Guid soruId);

    /// <summary>Baska bir sorunun kopyasini hedef quizin sonuna ekler.</summary>
    Task<SoruSonucu> KopyalaAsync(Guid hedefQuizId, Guid kaynakSoruId);

    /// <summary>Soru Deposu: kullanicinin tum sorulari (arama destekli).</summary>
    Task<List<SoruDeposuDto>> DepoListeleAsync(Guid kullaniciId, string? ara);

    /// <summary>Klasor gecersizse null.</summary>
    Task<TopluSonuc?> TopluTasiAsync(TopluSoruDto dto);

    /// <summary>Hedef quiz yoksa/kullanicinin degilse null.</summary>
    Task<TopluSonuc?> TopluKopyalaAsync(TopluSoruDto dto);

    Task<TopluSonuc> TopluSilAsync(TopluSoruDto dto);
}
