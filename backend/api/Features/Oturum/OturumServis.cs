using System.Globalization;
using System.Security.Cryptography;
using live_quiz.Features.Canli;
using live_quiz.Features.Oturum.Dtos;
using live_quiz.Features.Quiz;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Oturum;

/// <summary>Is kurallari: oturum acma (katilim kodu uretme) ve lobiye katilma.</summary>
public class OturumServis(IOturumRepository repository, IQuizRepository quizRepository, ICanliBildirim bildirim)
    : IOturumServis
{
    public const int KodUzunlugu = 6;

    // Ekrandan okurken karisan karakterler (0-O, 1-I) bilerek yok
    private const string KodKarakterleri = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public async Task<OturumSonucu> OlusturAsync(OturumOlusturDto dto)
    {
        var quiz = await quizRepository.SorularlaGetirAsync(dto.QuizId);
        if (quiz == null || quiz.KullaniciId != dto.HostKullaniciId)
            return OturumSonucu.Hatali("Quiz bulunamadı.", 404);

        if (quiz.Sorular.Count == 0)
            return OturumSonucu.Hatali("Oturum başlatmak için quizde en az bir soru olmalı.");

        var oturum = new Oturum
        {
            QuizId = quiz.Id,
            HostKullaniciId = dto.HostKullaniciId,
            KatilimKodu = await BenzersizKodUretAsync(),
            Durum = OturumDurumu.Lobi,
            PuanlamaTuru = dto.PuanlamaTuru,
            IlerlemeTuru = dto.IlerlemeTuru
        };
        await repository.EkleAsync(oturum);

        return new OturumSonucu(ToDto(oturum, quiz.Baslik));
    }

    public async Task<KatilimSonucu> KatilAsync(OturumaKatilDto dto)
    {
        // ToUpperInvariant: Turkce kulturde "i" harfi "İ" olur ve kod eslesmezdi
        var kod = dto.KatilimKodu.Trim().ToUpperInvariant();
        var takmaAd = dto.TakmaAd.Trim();

        var oturum = await repository.KodIleGetirAsync(kod);
        if (oturum == null)
            return KatilimSonucu.Hatali("Oturum bulunamadı. Kodu kontrol et.", 404);

        if (oturum.Durum != OturumDurumu.Lobi)
            return KatilimSonucu.Hatali("Bu oturum artık katılıma açık değil.");

        if (oturum.Katilimcilar.Any(k => AyniAd(k.TakmaAd, takmaAd)))
            return TakmaAdKullaniliyor();

        if (dto.KullaniciId is { } kullaniciId && !await quizRepository.KullaniciVarMiAsync(kullaniciId))
            return KatilimSonucu.Hatali("Kullanıcı bulunamadı.");

        var katilimci = new OturumKatilimcisi
        {
            OturumId = oturum.Id,
            KullaniciId = dto.KullaniciId,
            GeciciMi = dto.KullaniciId == null,
            TakmaAd = takmaAd,
            ToplamPuan = 0,
            Anahtar = Convert.ToHexString(RandomNumberGenerator.GetBytes(16))
        };

        try
        {
            await repository.KatilimciEkleAsync(katilimci);
        }
        catch (DbUpdateException)
        {
            // Iki kisi ayni anda ayni adla katildiysa ikincisini veritabanindaki unique indeks durdurur
            return TakmaAdKullaniliyor();
        }

        // Lobi ekrani aninda guncellensin
        await bildirim.YenileAsync(oturum.Id);

        return new KatilimSonucu(new KatilimBilgisiDto(
            oturum.Id, katilimci.Id, katilimci.TakmaAd, katilimci.GeciciMi, katilimci.Anahtar));
    }

    public async Task<OturumDto?> DetayGetirAsync(Guid oturumId)
    {
        var oturum = await repository.IdIleGetirAsync(oturumId);
        return oturum == null ? null : ToDto(oturum, oturum.Quiz?.Baslik ?? "");
    }

    private async Task<string> BenzersizKodUretAsync()
    {
        string kod;
        do
        {
            kod = RandomNumberGenerator.GetString(KodKarakterleri, KodUzunlugu);
        } while (await repository.KatilimKoduVarMiAsync(kod));
        return kod;
    }

    /// <summary>Buyuk/kucuk harf duyarsiz; Turkce'deki i-İ ve ı-I eslesmesini de kapsar ("ALİ" = "ali").</summary>
    private static bool AyniAd(string a, string b)
        => string.Equals(a, b, StringComparison.OrdinalIgnoreCase)
           || string.Compare(a, b, Turkce, CompareOptions.IgnoreCase) == 0;

    private static KatilimSonucu TakmaAdKullaniliyor()
        => KatilimSonucu.Hatali("Bu takma ad bu oturumda kullanılıyor.", 409);

    private static OturumDto ToDto(Oturum o, string quizBasligi) => new(
        o.Id, o.QuizId, quizBasligi, o.KatilimKodu, o.Durum, o.PuanlamaTuru, o.IlerlemeTuru,
        o.Katilimcilar
            .Select(k => new KatilimciDto(k.Id, k.TakmaAd, k.GeciciMi, k.ToplamPuan, k.OlusturulmaTarihi))
            .ToList());
}
