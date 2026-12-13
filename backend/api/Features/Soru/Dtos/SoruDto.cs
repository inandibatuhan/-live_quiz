namespace live_quiz.Features.Soru.Dtos;

public record SecenekDto(Guid Id, string? Metin, int Sira, bool DogruMu);

public record SoruDto(
    Guid Id,
    SoruTuru SoruTuru,
    string Metin,
    int Sira,
    int SureSaniye,
    int Puan,
    List<SecenekDto> Secenekler,
    Guid? KlasorId = null
);
