namespace live_quiz.Features.Oyun;

/// <summary>
/// Cevabin nasil degerlendirildigi. Coktan secmeli cevap aninda puanlanir: Gerekmiyor.
/// Bekliyor / Tamamlandi / Hata ileride (5. hafta) yapay zekanin puanlayacagi klasik cevaplar icin.
/// </summary>
public enum DegerlendirmeDurumu
{
    Gerekmiyor,
    Bekliyor,
    Tamamlandi,
    Hata
}
