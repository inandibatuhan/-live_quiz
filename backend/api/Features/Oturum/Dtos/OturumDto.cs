using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oturum.Dtos;

/// <summary>Lobi ekraninin verisi.</summary>
public record OturumDto(
    Guid Id,
    Guid QuizId,
    string QuizBasligi,
    string KatilimKodu,
    OturumDurumu Durum,
    PuanlamaTuru PuanlamaTuru,
    IlerlemeTuru IlerlemeTuru,
    List<KatilimciDto> Katilimcilar
);

public record KatilimciDto(
    Guid Id,
    string TakmaAd,
    bool GeciciMi,
    int ToplamPuan,
    DateTime OlusturulmaTarihi
);
