using live_quiz.Features.Oyun.Dtos;

namespace live_quiz.Features.Oyun;

/// <summary>
/// Canli oyun akisi. Oturum bulunamazsa null doner (404).
/// Kural bozulursa (ornegin oyun zaten basladi) OyunKuraliHatasi firlatilir (400).
/// </summary>
public interface IOyunServis
{
    Task<OyunDurumDto?> BaslatAsync(Guid oturumId);
    /// <param name="beklenenSira">
    /// Istege bagli: ekranin gordugu soru sirasi. Sunucudaki sira farkliysa (cift tiklama) hicbir sey yapilmaz,
    /// boylece ayni anda iki "Sonraki Soru" istegi gelse de soru atlanmaz.
    /// </param>
    Task<OyunDurumDto?> SonrakiSoruAsync(Guid oturumId, int? beklenenSira = null);
    Task<OyunDurumDto?> DurumGetirAsync(Guid oturumId);
    Task<CevapSonucDto> CevaplaAsync(Guid oturumId, CevapGonderDto dto);
    Task<OturumSonucDto?> SonuclariGetirAsync(Guid oturumId);

    /// <summary>Gorevde yok (ek): lobiyi kapatir veya oyunu erken bitirir.</summary>
    Task<OyunDurumDto?> BitirAsync(Guid oturumId);
}

/// <summary>Is kurali hatasi; controller bunu 400 Bad Request'e cevirir.</summary>
public class OyunKuraliHatasi(string mesaj) : Exception(mesaj);
