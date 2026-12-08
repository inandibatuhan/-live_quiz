namespace live_quiz.Features.OrnekTablo.Dtos;

/// <summary>Listeleme veya tekil getirmede istemciye dönülen temiz veri modeli.</summary>
public record OrnekTabloDto(
    Guid Id,
    string Baslik,
    string? Aciklama,
    bool AktifMi,
    DateTime OlusturulmaTarihi,
    DateTime? GuncellenmeTarihi
);
