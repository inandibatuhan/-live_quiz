using live_quiz.Data;
using live_quiz.Features.Canli.Dtos;
using live_quiz.Features.Oturum;
using live_quiz.Features.Quiz;
using live_quiz.Features.Soru;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Canli;

public interface ICanliServis
{
    Task<CanliSonuc<SunucuGorunumu>> SunucuGorunumuAsync(Guid oturumId, Guid kullaniciId);
    Task<CanliSonuc<SunucuGorunumu>> IlerleAsync(Guid oturumId, SunucuIslemDto dto);
    Task<CanliSonuc<SunucuGorunumu>> BitirAsync(Guid oturumId, Guid kullaniciId);
    Task<CanliSonuc<OyuncuGorunumu>> OyuncuGorunumuAsync(Guid katilimciId, string anahtar);
    Task<CanliSonuc<OyuncuGorunumu>> CevapVerAsync(Guid katilimciId, CevapVerDto dto);
}

/// <summary>Degisiklik olunca oturumdaki herkese "yenile" sinyali gonderir (SignalR).</summary>
public interface ICanliBildirim
{
    Task YenileAsync(Guid oturumId);
}

/// <summary>
/// Canli quiz akisi. Her degisiklikten sonra istemcilere sinyal gider; istemciler
/// kendi gorunumlerini (sunucu / oyuncu) REST ile tekrar ceker. Boylece dogru cevap
/// gibi gizli bilgiler sadece gormesi gerekene gider.
/// </summary>
public class CanliServis(AppDbContext db, ICanliBildirim bildirim) : ICanliServis
{
    /// <summary>Ag gecikmesi icin sure dolduktan sonra taninan ek sure.</summary>
    public const int EkSureMs = 1000;

    // ---------------- SUNUCU (quizi yoneten) ----------------

    public async Task<CanliSonuc<SunucuGorunumu>> SunucuGorunumuAsync(Guid oturumId, Guid kullaniciId)
    {
        var oturum = await SunucuOturumuAsync(oturumId, kullaniciId);
        return oturum == null
            ? CanliSonuc<SunucuGorunumu>.Hatali("Oturum bulunamadı.", 404)
            : CanliSonuc<SunucuGorunumu>.Tamam(await SunucuGorunumuOlusturAsync(oturum));
    }

    public async Task<CanliSonuc<SunucuGorunumu>> IlerleAsync(Guid oturumId, SunucuIslemDto dto)
    {
        var oturum = await SunucuOturumuAsync(oturumId, dto.KullaniciId);
        if (oturum == null)
            return CanliSonuc<SunucuGorunumu>.Hatali("Oturum bulunamadı.", 404);

        // Ayni anda iki istek gelirse (sure doldu + butona basildi) soru atlanmasin:
        // istemcinin gordugu durum guncel degilse hicbir sey yapmadan guncel durumu don.
        var eskiIstek = (dto.BeklenenDurum != null && dto.BeklenenDurum != oturum.Durum)
                        || (dto.BeklenenSoruNo != null && dto.BeklenenSoruNo != (oturum.AktifSoruSirasi ?? 0));
        if (!eskiIstek)
        {
            switch (oturum.Durum)
            {
                case OturumDurumu.Lobi:
                    if (oturum.Katilimcilar.Count == 0)
                        return CanliSonuc<SunucuGorunumu>.Hatali("Başlatmak için en az bir katılımcı gerekli.");
                    if (!await SonrakiSoruyaGecAsync(oturum))
                        return CanliSonuc<SunucuGorunumu>.Hatali("Quizde soru kalmamış.");
                    oturum.BaslamaTarihi = DateTime.UtcNow;
                    break;
                case OturumDurumu.SoruAktif:
                    oturum.Durum = OturumDurumu.SoruSonucu;
                    break;
                case OturumDurumu.SoruSonucu:
                    if (!await SonrakiSoruyaGecAsync(oturum))
                        Bitir(oturum);
                    break;
                case OturumDurumu.Tamamlandi or OturumDurumu.Iptal:
                    return CanliSonuc<SunucuGorunumu>.Hatali("Oturum zaten bitti.");
            }

            await db.SaveChangesAsync();
            await bildirim.YenileAsync(oturum.Id);
        }

        return CanliSonuc<SunucuGorunumu>.Tamam(await SunucuGorunumuOlusturAsync(oturum));
    }

    public async Task<CanliSonuc<SunucuGorunumu>> BitirAsync(Guid oturumId, Guid kullaniciId)
    {
        var oturum = await SunucuOturumuAsync(oturumId, kullaniciId);
        if (oturum == null)
            return CanliSonuc<SunucuGorunumu>.Hatali("Oturum bulunamadı.", 404);

        if (oturum.Durum is not (OturumDurumu.Tamamlandi or OturumDurumu.Iptal))
        {
            Bitir(oturum);
            await db.SaveChangesAsync();
            await bildirim.YenileAsync(oturum.Id);
        }
        return CanliSonuc<SunucuGorunumu>.Tamam(await SunucuGorunumuOlusturAsync(oturum));
    }

    // ---------------- KATILIMCI ----------------

    public async Task<CanliSonuc<OyuncuGorunumu>> OyuncuGorunumuAsync(Guid katilimciId, string anahtar)
    {
        var katilimci = await KatilimciGetirAsync(katilimciId, anahtar);
        return katilimci == null
            ? CanliSonuc<OyuncuGorunumu>.Hatali("Katılımcı bulunamadı. Oyuna yeniden katıl.", 404)
            : CanliSonuc<OyuncuGorunumu>.Tamam(await OyuncuGorunumuOlusturAsync(katilimci));
    }

    public async Task<CanliSonuc<OyuncuGorunumu>> CevapVerAsync(Guid katilimciId, CevapVerDto dto)
    {
        var katilimci = await KatilimciGetirAsync(katilimciId, dto.Anahtar);
        if (katilimci == null)
            return CanliSonuc<OyuncuGorunumu>.Hatali("Katılımcı bulunamadı. Oyuna yeniden katıl.", 404);

        var oturum = await db.Set<Oturum.Oturum>().Include(o => o.Katilimcilar)
            .FirstAsync(o => o.Id == katilimci.OturumId);
        if (oturum.Durum != OturumDurumu.SoruAktif || oturum.AktifSoruId == null || oturum.SoruBaslangic == null)
            return CanliSonuc<OyuncuGorunumu>.Hatali("Şu an cevap verilecek bir soru yok.");

        var soru = await db.Set<Soru.Soru>().Include(s => s.Secenekler)
            .FirstAsync(s => s.Id == oturum.AktifSoruId);
        var secenek = soru.Secenekler.FirstOrDefault(s => s.Id == dto.SecenekId);
        if (secenek == null)
            return CanliSonuc<OyuncuGorunumu>.Hatali("Geçersiz seçenek.");

        var gecenMs = (int)(DateTime.UtcNow - oturum.SoruBaslangic.Value).TotalMilliseconds;
        if (gecenMs > soru.SureSaniye * 1000 + EkSureMs)
            return CanliSonuc<OyuncuGorunumu>.Hatali("Süre doldu!");

        if (await db.Set<KatilimciCevap>().AnyAsync(c => c.KatilimciId == katilimci.Id && c.SoruId == soru.Id))
            return CanliSonuc<OyuncuGorunumu>.Hatali("Bu soruyu zaten cevapladın.", 409);

        var puan = PuanHesapla(oturum.PuanlamaTuru, soru.Puan, soru.SureSaniye, gecenMs, secenek.DogruMu);
        db.Set<KatilimciCevap>().Add(new KatilimciCevap
        {
            KatilimciId = katilimci.Id,
            SoruId = soru.Id,
            SecenekId = secenek.Id,
            DogruMu = secenek.DogruMu,
            Puan = puan,
            SureMs = Math.Max(0, gecenMs)
        });
        katilimci.ToplamPuan += puan;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return CanliSonuc<OyuncuGorunumu>.Hatali("Bu soruyu zaten cevapladın.", 409);
        }

        // Herkes cevapladiysa beklemeden sonuca gec
        var katilimciIdleri = oturum.Katilimcilar.Select(k => k.Id).ToList();
        var cevapSayisi = await db.Set<KatilimciCevap>()
            .CountAsync(c => c.SoruId == soru.Id && katilimciIdleri.Contains(c.KatilimciId));
        if (cevapSayisi >= katilimciIdleri.Count)
        {
            oturum.Durum = OturumDurumu.SoruSonucu;
            await db.SaveChangesAsync();
        }

        await bildirim.YenileAsync(oturum.Id);
        return CanliSonuc<OyuncuGorunumu>.Tamam(await OyuncuGorunumuOlusturAsync(katilimci));
    }

    // ---------------- PUANLAMA (saf fonksiyonlar, birim test edilir) ----------------

    /// <summary>
    /// Yanlis cevap 0 puan. Statik: sorunun puani. HizaBagli: aninda cevap tam puan,
    /// sure sonunda yarim puan; arasi dogrusal.
    /// </summary>
    public static int PuanHesapla(PuanlamaTuru tur, int soruPuani, int sureSaniye, int gecenMs, bool dogruMu)
    {
        if (!dogruMu)
            return 0;
        if (tur == PuanlamaTuru.Statik)
            return soruPuani;

        var toplamMs = Math.Max(1, sureSaniye * 1000);
        var oran = Math.Clamp((double)gecenMs / toplamMs, 0, 1);
        return (int)Math.Round(soruPuani * (1 - oran / 2));
    }

    public static int KalanMs(Oturum.Oturum oturum, int sureSaniye, DateTime simdi)
    {
        if (oturum.Durum != OturumDurumu.SoruAktif || oturum.SoruBaslangic == null)
            return 0;
        var kalan = sureSaniye * 1000 - (simdi - oturum.SoruBaslangic.Value).TotalMilliseconds;
        return (int)Math.Max(0, kalan);
    }

    /// <summary>Puana gore siralama; esit puanlilar ayni sirayi alir (1, 1, 3).</summary>
    public static List<SiralamaDto> Siralama(IEnumerable<OturumKatilimcisi> katilimcilar)
    {
        var sirali = katilimcilar.OrderByDescending(k => k.ToplamPuan).ThenBy(k => k.OlusturulmaTarihi).ToList();
        var sonuc = new List<SiralamaDto>();
        for (var i = 0; i < sirali.Count; i++)
        {
            var sira = i > 0 && sirali[i].ToplamPuan == sirali[i - 1].ToplamPuan ? sonuc[i - 1].Sira : i + 1;
            sonuc.Add(new SiralamaDto(sira, sirali[i].Id, sirali[i].TakmaAd, sirali[i].ToplamPuan));
        }
        return sonuc;
    }

    // ---------------- YARDIMCILAR ----------------

    private Task<Oturum.Oturum?> SunucuOturumuAsync(Guid oturumId, Guid kullaniciId)
        => db.Set<Oturum.Oturum>().Include(o => o.Katilimcilar)
            .FirstOrDefaultAsync(o => o.Id == oturumId && o.HostKullaniciId == kullaniciId);

    private Task<OturumKatilimcisi?> KatilimciGetirAsync(Guid katilimciId, string anahtar)
        => db.Set<OturumKatilimcisi>().FirstOrDefaultAsync(k => k.Id == katilimciId && k.Anahtar == anahtar);

    private Task<List<Soru.Soru>> SorularAsync(Guid quizId)
        => db.Set<Soru.Soru>().Include(s => s.Secenekler)
            .Where(s => s.QuizId == quizId && s.SilinmeTarihi == null)
            .OrderBy(s => s.Sira).AsNoTracking().ToListAsync();

    private async Task<bool> SonrakiSoruyaGecAsync(Oturum.Oturum oturum)
    {
        var sorular = await SorularAsync(oturum.QuizId);
        var gecilen = oturum.AktifSoruSirasi ?? 0;
        if (gecilen >= sorular.Count)
            return false;

        var soru = sorular[gecilen];
        oturum.AktifSoruSirasi = gecilen + 1;
        oturum.AktifSoruId = soru.Id;
        oturum.SoruBaslangic = DateTime.UtcNow;
        oturum.Durum = OturumDurumu.SoruAktif;
        return true;
    }

    private static void Bitir(Oturum.Oturum oturum)
    {
        // Hic baslamadan kapatilan lobi "iptal" sayilir
        oturum.Durum = oturum.Durum == OturumDurumu.Lobi ? OturumDurumu.Iptal : OturumDurumu.Tamamlandi;
        oturum.BitisTarihi = DateTime.UtcNow;
    }

    private async Task<(string Baslik, List<Soru.Soru> Sorular, Soru.Soru? Aktif, Dictionary<Guid, int> Sayilar)>
        OrtakVeriAsync(Oturum.Oturum oturum)
    {
        var baslik = await db.Set<Quiz.Quiz>().Where(q => q.Id == oturum.QuizId).Select(q => q.Baslik).FirstAsync();
        var sorular = await SorularAsync(oturum.QuizId);
        var aktif = oturum.AktifSoruId == null
            ? null
            : sorular.FirstOrDefault(s => s.Id == oturum.AktifSoruId)
              ?? await db.Set<Soru.Soru>().Include(s => s.Secenekler).AsNoTracking()
                  .FirstOrDefaultAsync(s => s.Id == oturum.AktifSoruId);

        var sayilar = new Dictionary<Guid, int>();
        if (aktif != null)
        {
            var katilimciIdleri = await db.Set<OturumKatilimcisi>().Where(k => k.OturumId == oturum.Id).Select(k => k.Id).ToListAsync();
            sayilar = await db.Set<KatilimciCevap>()
                .Where(c => c.SoruId == aktif.Id && katilimciIdleri.Contains(c.KatilimciId))
                .GroupBy(c => c.SecenekId)
                .Select(g => new { g.Key, Sayi = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Sayi);
        }
        return (baslik, sorular, aktif, sayilar);
    }

    private static CanliSoruDto SoruDto(Soru.Soru s, int soruNo, int toplam, bool dogruGoster, Dictionary<Guid, int>? sayilar)
        => new(s.Id, s.Metin, soruNo, toplam, s.SureSaniye, s.Puan,
            s.Secenekler.OrderBy(x => x.Sira)
                .Select(x => new CanliSecenekDto(x.Id, x.Metin ?? "", x.Sira,
                    dogruGoster ? x.DogruMu : null,
                    sayilar != null && sayilar.TryGetValue(x.Id, out var n) ? n : 0))
                .ToList());

    private async Task<SunucuGorunumu> SunucuGorunumuOlusturAsync(Oturum.Oturum oturum)
    {
        var (baslik, sorular, aktif, sayilar) = await OrtakVeriAsync(oturum);
        var katilimcilar = await db.Set<OturumKatilimcisi>().Where(k => k.OturumId == oturum.Id).AsNoTracking().ToListAsync();

        return new SunucuGorunumu(
            oturum.Id, oturum.KatilimKodu, baslik, oturum.Durum, oturum.PuanlamaTuru, oturum.IlerlemeTuru, sorular.Count,
            aktif == null ? null : SoruDto(aktif, oturum.AktifSoruSirasi ?? 0, sorular.Count, true, sayilar),
            aktif == null ? 0 : KalanMs(oturum, aktif.SureSaniye, DateTime.UtcNow),
            sayilar.Values.Sum(),
            Siralama(katilimcilar));
    }

    private async Task<OyuncuGorunumu> OyuncuGorunumuOlusturAsync(OturumKatilimcisi katilimci)
    {
        var oturum = await db.Set<Oturum.Oturum>().AsNoTracking().FirstAsync(o => o.Id == katilimci.OturumId);
        var (baslik, sorular, aktif, sayilar) = await OrtakVeriAsync(oturum);
        var katilimcilar = await db.Set<OturumKatilimcisi>().Where(k => k.OturumId == oturum.Id).AsNoTracking().ToListAsync();
        var siralama = Siralama(katilimcilar);
        var benim = siralama.First(s => s.KatilimciId == katilimci.Id);

        OyuncuCevabi? cevabim = null;
        if (aktif != null)
        {
            var c = await db.Set<KatilimciCevap>().AsNoTracking()
                .FirstOrDefaultAsync(x => x.KatilimciId == katilimci.Id && x.SoruId == aktif.Id);
            // Dogru/yanlis bilgisi soru bitene kadar gizli kalir
            var acik = oturum.Durum is OturumDurumu.SoruSonucu or OturumDurumu.Tamamlandi;
            if (c != null)
                cevabim = new OyuncuCevabi(c.SecenekId, acik && c.DogruMu, acik ? c.Puan : 0);
        }

        var sonucAcik = oturum.Durum is OturumDurumu.SoruSonucu or OturumDurumu.Tamamlandi;
        return new OyuncuGorunumu(
            oturum.Id, baslik, katilimci.TakmaAd, oturum.Durum, oturum.PuanlamaTuru,
            aktif == null || oturum.Durum == OturumDurumu.Tamamlandi
                ? null
                : SoruDto(aktif, oturum.AktifSoruSirasi ?? 0, sorular.Count, sonucAcik, sonucAcik ? sayilar : null),
            aktif == null ? 0 : KalanMs(oturum, aktif.SureSaniye, DateTime.UtcNow),
            cevabim,
            benim.Puan,
            benim.Sira,
            siralama.Count,
            sonucAcik ? siralama.Take(10).ToList() : []);
    }
}
