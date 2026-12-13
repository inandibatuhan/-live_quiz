using live_quiz.Common;

namespace live_quiz.Features.Not;

/// <summary>
/// Kullanicinin kisisel notu. Duz metin (Icerik) ve/veya isaretlenebilir
/// madde listesi (yapilacaklar gibi) icerebilir; klasorde saklanabilir.
/// </summary>
public class Not : TemelEntity
{
    public Guid KullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;

    /// <summary>Kart rengi: sari, pembe, mor, mavi, yesil.</summary>
    public string Renk { get; set; } = "sari";

    public bool Sabitlendi { get; set; }

    /// <summary>Klasor (bos = klasorsuz).</summary>
    public Guid? KlasorId { get; set; }

    public List<NotMadde> Maddeler { get; set; } = [];
}

/// <summary>Notun kutucuklu (isaretlenebilir) maddesi.</summary>
public class NotMadde : TemelEntity
{
    public Guid NotId { get; set; }
    public string Metin { get; set; } = string.Empty;
    public bool Tamamlandi { get; set; }
    public int Sira { get; set; }
}
