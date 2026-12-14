namespace live_quiz.Features.Oturum;

/// <summary>Lobi -> SoruAktif -> SoruSonucu -> SoruAktif ... -> Tamamlandi. Lobideyken kapatilirsa Iptal.</summary>
public enum OturumDurumu
{
    Lobi,
    SoruAktif,
    SoruSonucu,
    Tamamlandi,
    Iptal
}
