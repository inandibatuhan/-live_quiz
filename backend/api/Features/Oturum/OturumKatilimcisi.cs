using live_quiz.Common;
using live_quiz.Features.Canli;

namespace live_quiz.Features.Oturum;

/// <summary>Oturuma kod + takma ad ile katilan kisi. Uye olmasi gerekmez.</summary>
public class OturumKatilimcisi : TemelEntity
{
    public Guid OturumId { get; set; }

    /// <summary>Giris yapmis kullanici katildiysa dolu, misafirde null.</summary>
    public Guid? KullaniciId { get; set; }
    public bool GeciciMi { get; set; }

    public string TakmaAd { get; set; } = string.Empty;
    public int ToplamPuan { get; set; }
    public string? BaglantiId { get; set; }
    public DateTime? AyrilmaTarihi { get; set; }

    /// <summary>
    /// Semada yok: katilan kisiye verilen gizli anahtar. Baskasi onun yerine cevap gonderemesin
    /// ve sayfa yenilenince ayni katilimci olarak devam edebilsin diye tutulur.
    /// </summary>
    public string Anahtar { get; set; } = string.Empty;

    public List<KatilimciCevap> Cevaplar { get; set; } = [];
}
