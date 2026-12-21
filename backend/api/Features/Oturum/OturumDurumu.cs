namespace live_quiz.Features.Oturum;

/// <summary>Lobi -> SoruAktif -> SoruAktif ... -> Tamamlandi. Lobideyken kapatilirsa Iptal. SoruSonucu semada var, su an kullanilmiyor.</summary>
public enum OturumDurumu
{
    Lobi,
    SoruAktif,
    SoruSonucu,
    Tamamlandi,
    Iptal
}
