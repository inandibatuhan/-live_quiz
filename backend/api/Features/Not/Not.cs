using live_quiz.Common;

namespace live_quiz.Features.Not;

/// <summary>Kullanicinin kisisel notu (yapiskan not / not defteri).</summary>
public class Not : TemelEntity
{
    public Guid KullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;

    /// <summary>Kart rengi: sari, pembe, mor, mavi, yesil.</summary>
    public string Renk { get; set; } = "sari";

    public bool Sabitlendi { get; set; }
}
