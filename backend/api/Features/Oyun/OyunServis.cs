using live_quiz.Features.Canli;
using live_quiz.Features.Oturum;
using live_quiz.Features.Oyun.Dtos;
using live_quiz.Features.Quiz;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Oyun;

/// <summary>
/// Canli oyunun is kurallari: baslatma, sonraki soruya gecme, cevaplama/puanlama ve sonuclar.
/// Her degisiklikten sonra ekranlara SignalR ile "yenile" haberi gider (ekranlar ayrica 2 sn'de bir sorgular).
/// </summary>
public class OyunServis(IOyunRepository repository, ICanliBildirim bildirim) : IOyunServis
{
    // ---------------- HOST ----------------

    public async Task<OyunDurumDto?> BaslatAsync(Guid oturumId)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return null;

        if (oturum.Durum != OturumDurumu.Lobi)
            throw new OyunKuraliHatasi("Oyun zaten başladı veya bitti.");
        if (oturum.Katilimcilar.Count == 0)
            throw new OyunKuraliHatasi("Başlatmak için en az bir katılımcı gerekli.");

        var sorular = QuizSorulari(oturum);
        if (sorular.Count == 0)
            throw new OyunKuraliHatasi("Quizde hiç soru yok.");

        var simdi = DateTime.UtcNow;
        oturum.Durum = OturumDurumu.SoruAktif;
        oturum.BaslamaTarihi = simdi;
        oturum.AktifSoruSirasi = 1;

        // 1. soru icin OturumSorusu kaydi acilir
        var ilkSoru = OturumSorusuAc(oturum, sorular[0], 1, simdi);
        await repository.OturumSorusuEkleAsync(ilkSoru);

        await DurumDegistirAsync(oturum);
        return DurumOlustur(oturum, ilkSoru);
    }

    public async Task<OyunDurumDto?> SonrakiSoruAsync(Guid oturumId, int? beklenenSira = null)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return null;

        // Eski istek (ornegin cift tiklama): ekranin gordugu soru artik aktif degil -> degisiklik yapma, guncel durumu don
        if (beklenenSira != null && (oturum.Durum != OturumDurumu.SoruAktif || oturum.AktifSoruSirasi != beklenenSira))
            return await DurumGetirAsync(oturumId);

        if (oturum.Durum != OturumDurumu.SoruAktif)
            throw new OyunKuraliHatasi("Aktif bir soru yok: oyun başlamadı veya bitti.");

        var simdi = DateTime.UtcNow;

        // Aktif soru kapatilir
        var aktifSoru = await repository.AktifSoruyuGetirAsync(oturumId);
        if (aktifSoru != null)
            aktifSoru.BitisZamani = simdi;

        var sorular = QuizSorulari(oturum);
        var simdikiSira = oturum.AktifSoruSirasi ?? 0;
        OturumSorusu? yeniSoru = null;

        if (simdikiSira < sorular.Count)
        {
            // Quizde bir sonraki soru var: sira 1 artar, yeni OturumSorusu acilir.
            // sorular listesi 0'dan basladigi icin sorular[simdikiSira] bir sonraki sorudur.
            oturum.AktifSoruSirasi = simdikiSira + 1;
            yeniSoru = OturumSorusuAc(oturum, sorular[simdikiSira], simdikiSira + 1, simdi);
            await repository.OturumSorusuEkleAsync(yeniSoru);
        }
        else
        {
            // Soru kalmadi: oyun biter
            oturum.Durum = OturumDurumu.Tamamlandi;
            oturum.BitisTarihi = simdi;
        }

        await DurumDegistirAsync(oturum);
        return DurumOlustur(oturum, yeniSoru);
    }

    public async Task<OyunDurumDto?> BitirAsync(Guid oturumId)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return null;
        if (oturum.Durum is OturumDurumu.Tamamlandi or OturumDurumu.Iptal)
            return DurumOlustur(oturum, null);

        var simdi = DateTime.UtcNow;
        if (oturum.Durum == OturumDurumu.Lobi)
        {
            // Hic baslamadan kapatilan lobi
            oturum.Durum = OturumDurumu.Iptal;
        }
        else
        {
            var aktifSoru = await repository.AktifSoruyuGetirAsync(oturumId);
            if (aktifSoru != null)
                aktifSoru.BitisZamani = simdi;
            oturum.Durum = OturumDurumu.Tamamlandi;
        }
        oturum.BitisTarihi = simdi;

        await KaydetVeHaberVerAsync(oturum);
        return DurumOlustur(oturum, null);
    }

    // ---------------- HERKES ----------------

    public async Task<OyunDurumDto?> DurumGetirAsync(Guid oturumId)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return null;

        var aktifSoru = oturum.Durum == OturumDurumu.SoruAktif
            ? await repository.AktifSoruyuGetirAsync(oturumId)
            : null;
        return DurumOlustur(oturum, aktifSoru);
    }

    // ---------------- OYUNCU ----------------

    public async Task<CevapSonucDto> CevaplaAsync(Guid oturumId, CevapGonderDto dto)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return CevapSonucDto.Hatali("Oturum bulunamadı.", 404);

        if (oturum.Durum != OturumDurumu.SoruAktif)
            return CevapSonucDto.Hatali("Şu an cevap verilecek aktif bir soru yok.");

        // Katilimci bu oturuma ait olmali
        var katilimci = oturum.Katilimcilar.FirstOrDefault(k => k.Id == dto.OturumKatilimcisiId);
        if (katilimci == null)
            return CevapSonucDto.Hatali("Bu oturumun katılımcısı değilsin.");

        var aktifSoru = await repository.AktifSoruyuGetirAsync(oturumId);
        if (aktifSoru?.Soru == null)
            return CevapSonucDto.Hatali("Şu an cevap verilecek aktif bir soru yok.");

        if (await repository.CevapVerdiMiAsync(aktifSoru.Id, katilimci.Id))
            return CevapSonucDto.Hatali("Bu soruya zaten cevap verdiniz", 409);

        var secenek = aktifSoru.Soru.Secenekler.FirstOrDefault(s => s.Id == dto.SecenekId);
        if (secenek == null)
            return CevapSonucDto.Hatali("Geçersiz seçenek.");

        // Sure istemciden alinmaz, sunucuda hesaplanir (hile yapilamasin)
        var cevapSuresiMs = (int)(DateTime.UtcNow - aktifSoru.BaslamaZamani).TotalMilliseconds;
        var kazanilanPuan = PuanHesapla(oturum.PuanlamaTuru, aktifSoru.Puan, aktifSoru.SureSaniye, cevapSuresiMs, secenek.DogruMu);

        await repository.CevapEkleAsync(new OturumCevabi
        {
            OturumSorusuId = aktifSoru.Id,
            OturumKatilimcisiId = katilimci.Id,
            SecenekId = secenek.Id,
            CevapSuresiMs = cevapSuresiMs,
            DogruMu = secenek.DogruMu,
            DegerlendirmeDurumu = DegerlendirmeDurumu.Gerekmiyor,
            KazanilanPuan = kazanilanPuan
        });
        katilimci.ToplamPuan += kazanilanPuan;

        try
        {
            await KaydetVeHaberVerAsync(oturum);
        }
        catch (DbUpdateException)
        {
            // Ayni anda iki cevap gelirse veritabanindaki benzersiz indeks ikincisini durdurur
            return CevapSonucDto.Hatali("Bu soruya zaten cevap verdiniz", 409);
        }

        return new CevapSonucDto(true, secenek.DogruMu ? "Doğru!" : "Yanlış", secenek.DogruMu, kazanilanPuan, katilimci.ToplamPuan);
    }

    // ---------------- SONUCLAR ----------------

    public async Task<OturumSonucDto?> SonuclariGetirAsync(Guid oturumId)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return null;

        var sorulanlar = await repository.OturumSorulariniCevaplarlaGetirAsync(oturumId);
        var tumCevaplar = sorulanlar.SelectMany(os => os.Cevaplar).ToList();

        // Siralama: puani yuksek olan ustte; esitlikte once katilan once gelir. 1, 2, 3... diye numaralanir.
        var siralama = oturum.Katilimcilar
            .OrderByDescending(k => k.ToplamPuan)
            .ThenBy(k => k.OlusturulmaTarihi)
            .Select((k, i) => new SiralamaItemDto(
                i + 1,
                k.Id,
                k.TakmaAd,
                k.ToplamPuan,
                tumCevaplar.Count(c => c.OturumKatilimcisiId == k.Id && c.DogruMu == true)))
            .ToList();

        // Her soru icin: kac cevap geldi, kaci dogru, hangi sik kac kez secildi
        var istatistikler = sorulanlar.Select(os =>
        {
            var toplamCevap = os.Cevaplar.Count;
            var dogruSayisi = os.Cevaplar.Count(c => c.DogruMu == true);

            var dagilim = (os.Soru?.Secenekler ?? [])
                .OrderBy(s => s.Sira)
                .Select(s =>
                {
                    var secilme = os.Cevaplar.Count(c => c.SecenekId == s.Id);
                    return new SecenekIstatistikDto(s.Id, s.Metin ?? "", s.DogruMu, secilme, Yuzde(secilme, toplamCevap));
                })
                .ToList();

            return new SoruIstatistikDto(os.Sira, os.Soru?.Metin ?? "", toplamCevap, dogruSayisi,
                Yuzde(dogruSayisi, toplamCevap), dagilim);
        }).ToList();

        return new OturumSonucDto(oturum.Quiz?.Baslik ?? "", oturum.Durum, siralama, istatistikler);
    }

    // ---------------- PUANLAMA (birim testlerde dogrudan denenir) ----------------

    /// <summary>
    /// Yanlis cevap 0 puan. Statik: sorunun puani.
    /// HizaBagli: aninda cevap tam puan, sure sonunda yarim puan; arasi dogrusal.
    /// </summary>
    public static int PuanHesapla(PuanlamaTuru tur, int puan, int sureSaniye, int cevapSuresiMs, bool dogruMu)
    {
        if (!dogruMu)
            return 0;
        if (tur == PuanlamaTuru.Statik)
            return puan;

        var oran = Math.Clamp(1.0 - (double)cevapSuresiMs / (sureSaniye * 1000), 0, 1);
        return (int)Math.Round(puan * (0.5 + 0.5 * oran));
    }

    // ---------------- YARDIMCILAR ----------------

    /// <summary>Quizin silinmemis sorulari, quizdeki sirasiyla.</summary>
    private static List<Soru.Soru> QuizSorulari(Oturum.Oturum oturum)
        => (oturum.Quiz?.Sorular ?? [])
            .Where(s => s.SilinmeTarihi == null)
            .OrderBy(s => s.Sira)
            .ToList();

    /// <summary>Yeni oturum sorusu: Puan ve SureSaniye sorudan kopyalanir.</summary>
    private static OturumSorusu OturumSorusuAc(Oturum.Oturum oturum, Soru.Soru soru, int sira, DateTime simdi) => new()
    {
        OturumId = oturum.Id,
        SoruId = soru.Id,
        Soru = soru,
        Sira = sira,
        Puan = soru.Puan,
        SureSaniye = soru.SureSaniye,
        BaslamaZamani = simdi
    };

    private async Task KaydetVeHaberVerAsync(Oturum.Oturum oturum)
    {
        await repository.KaydetAsync();
        await bildirim.YenileAsync(oturum.Id);
    }

    /// <summary>
    /// Ornegin "Sonraki Soru"ya ayni anda iki kez basildi: (OturumId, Sira) benzersiz indeksi
    /// ikinci kaydi durdurur, boylece soru atlanmaz. Bunu anlasilir bir hataya ceviririz.
    /// </summary>
    private async Task DurumDegistirAsync(Oturum.Oturum oturum)
    {
        try
        {
            await KaydetVeHaberVerAsync(oturum);
        }
        catch (DbUpdateException)
        {
            throw new OyunKuraliHatasi("Bu işlem az önce yapıldı. Ekran yenileniyor.");
        }
    }

    private static int Yuzde(int parca, int toplam)
        => toplam == 0 ? 0 : (int)Math.Round(100.0 * parca / toplam);

    private static OyunDurumDto DurumOlustur(Oturum.Oturum oturum, OturumSorusu? aktifSoru)
    {
        AktifSoruDto? soruDto = null;
        if (aktifSoru?.Soru != null)
        {
            var gecenMs = (DateTime.UtcNow - aktifSoru.BaslamaZamani).TotalMilliseconds;
            var kalanMs = (int)Math.Max(0, aktifSoru.SureSaniye * 1000 - gecenMs);
            soruDto = new AktifSoruDto(
                aktifSoru.Id,
                aktifSoru.Soru.Metin,
                aktifSoru.SureSaniye,
                aktifSoru.Puan,
                aktifSoru.BaslamaZamani,
                kalanMs,
                aktifSoru.Soru.Secenekler
                    .OrderBy(s => s.Sira)
                    .Select(s => new OyunSecenekDto(s.Id, s.Metin ?? "", s.Sira)) // DogruMu yok!
                    .ToList());
        }

        return new OyunDurumDto(
            oturum.Id,
            oturum.Quiz?.Baslik ?? "",
            oturum.Durum,
            oturum.IlerlemeTuru,
            oturum.PuanlamaTuru,
            oturum.AktifSoruSirasi ?? 0,
            QuizSorulari(oturum).Count,
            soruDto,
            aktifSoru?.Cevaplar.Count ?? 0,
            oturum.Katilimcilar.Count);
    }
}
