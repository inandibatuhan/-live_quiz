using live_quiz.Features.Quiz;
using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Soru;

/// <summary>
/// Coktan secmeli soru is kurallari:
///  - Quiz var olmali
///  - 2-4 secenek, tam olarak 1 dogru
///  - SoruTuru her zaman CoktanSecmeli
///  - Sira = en buyuk sira + 1; secenek siralari 1, 2, 3, 4
/// </summary>
public class SoruServis(ISoruRepository repository, IQuizRepository quizRepository) : ISoruServis
{
    public const int EnAzSecenek = 2;
    public const int EnFazlaSecenek = 4;

    public async Task<SoruSonucu> EkleAsync(Guid quizId, SoruEkleDto dto)
    {
        if (!await quizRepository.VarMiAsync(quizId))
            return SoruSonucu.QuizYok();

        var secenekler = dto.Secenekler ?? [];
        var hata = SecenekHatasi(secenekler) ?? await KlasorHatasiAsync(quizId, dto.KlasorId);
        if (hata != null)
            return SoruSonucu.Hata(hata);

        var soru = new Soru
        {
            QuizId = quizId,
            SoruTuru = SoruTuru.CoktanSecmeli,
            Metin = dto.Metin.Trim(),
            Sira = await repository.EnBuyukSiraAsync(quizId) + 1,
            SureSaniye = dto.SureSaniye,
            Puan = dto.Puan,
            KlasorId = dto.KlasorId,
            Secenekler = secenekler
                .Select((s, i) => new Secenek { Metin = s.Metin.Trim(), DogruMu = s.DogruMu, Sira = i + 1 })
                .ToList()
        };

        await repository.EkleAsync(soru);
        return SoruSonucu.Tamam(ToDto(soru));
    }

    public async Task<List<SoruDto>?> ListeleAsync(Guid quizId)
    {
        if (!await quizRepository.VarMiAsync(quizId))
            return null;

        var sorular = await repository.QuizeGoreListeleAsync(quizId);
        return sorular.OrderBy(s => s.Sira).Select(ToDto).ToList();
    }

    public async Task<SoruSonucu> GuncelleAsync(Guid quizId, Guid soruId, SoruEkleDto dto)
    {
        var soru = await repository.GetirAsync(quizId, soruId);
        if (soru == null)
            return SoruSonucu.SoruYok();

        var yeniSecenekler = dto.Secenekler ?? [];
        var hata = SecenekHatasi(yeniSecenekler) ?? await KlasorHatasiAsync(quizId, dto.KlasorId);
        if (hata != null)
            return SoruSonucu.Hata(hata);

        soru.Metin = dto.Metin.Trim();
        soru.SureSaniye = dto.SureSaniye;
        soru.Puan = dto.Puan;
        soru.KlasorId = dto.KlasorId;
        soru.GuncellenmeTarihi = DateTime.UtcNow;

        // Secenekler yerinde guncellenir: (SoruId, Sira) benzersiz oldugu icin
        // once mevcutlar degistirilir, fazlalar silinir, eksikler eklenir.
        var mevcut = soru.Secenekler.OrderBy(s => s.Sira).ToList();
        for (var i = 0; i < yeniSecenekler.Count; i++)
        {
            if (i < mevcut.Count)
            {
                mevcut[i].Metin = yeniSecenekler[i].Metin.Trim();
                mevcut[i].DogruMu = yeniSecenekler[i].DogruMu;
            }
            else
            {
                var yeni = new Secenek
                {
                    SoruId = soru.Id,
                    Metin = yeniSecenekler[i].Metin.Trim(),
                    DogruMu = yeniSecenekler[i].DogruMu,
                    Sira = i + 1
                };
                await repository.SecenekEkleAsync(yeni);
                if (!soru.Secenekler.Contains(yeni))
                    soru.Secenekler.Add(yeni);
            }
        }
        foreach (var fazla in mevcut.Skip(yeniSecenekler.Count))
        {
            soru.Secenekler.Remove(fazla);
            await repository.SecenekSilAsync(fazla);
        }

        try
        {
            await repository.KaydetAsync();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            // Gecmis canli oturumlarda secilmis bir secenek silinemez (cevap kayitlari ona bagli)
            return SoruSonucu.Hata("Bu soru canlı oyunda cevaplandığı için seçenek sayısı azaltılamaz. Seçenek metinlerini değiştirebilirsin.");
        }
        return SoruSonucu.Tamam(ToDto(soru), "Soru güncellendi");
    }

    public async Task<bool> SilAsync(Guid quizId, Guid soruId)
    {
        var soru = await repository.GetirAsync(quizId, soruId);
        if (soru == null)
            return false;

        // Soft delete: gecmis canli oturumlardaki cevaplar bozulmasin
        soru.SilinmeTarihi = DateTime.UtcNow;
        await repository.KaydetAsync();
        return true;
    }

    public async Task<SoruSonucu> KopyalaAsync(Guid hedefQuizId, Guid kaynakSoruId)
    {
        if (!await quizRepository.VarMiAsync(hedefQuizId))
            return SoruSonucu.QuizYok();

        var kaynak = await repository.IdIleGetirAsync(kaynakSoruId);
        if (kaynak == null)
            return SoruSonucu.SoruYok();

        var kopya = new Soru
        {
            QuizId = hedefQuizId,
            SoruTuru = kaynak.SoruTuru,
            Metin = kaynak.Metin,
            Sira = await repository.EnBuyukSiraAsync(hedefQuizId) + 1,
            SureSaniye = kaynak.SureSaniye,
            Puan = kaynak.Puan,
            KlasorId = kaynak.KlasorId,
            Secenekler = kaynak.Secenekler.OrderBy(s => s.Sira)
                .Select(s => new Secenek { Metin = s.Metin, DogruMu = s.DogruMu, Sira = s.Sira })
                .ToList()
        };

        await repository.EkleAsync(kopya);
        return SoruSonucu.Tamam(ToDto(kopya), "Soru quize kopyalandı");
    }

    public async Task<List<SoruDeposuDto>> DepoListeleAsync(Guid kullaniciId, string? ara)
    {
        var kayitlar = await repository.KullaniciyaGoreListeleAsync(kullaniciId, ara);
        return kayitlar.Select(k => new SoruDeposuDto(k.QuizId, k.QuizBaslik, ToDto(k.Soru))).ToList();
    }

    // ---------------- SORU DEPOSU TOPLU ISLEMLER ----------------

    public const int TopluEnFazla = 200;

    /// <summary>Secili sorulari bir klasore tasir (KlasorId bos ise klasorden cikarir).</summary>
    public async Task<TopluSonuc?> TopluTasiAsync(TopluSoruDto dto)
    {
        if (dto.KlasorId != null && !await repository.KlasorGecerliMiAsync(dto.KlasorId, dto.KullaniciId))
            return null;

        var sorular = await repository.KullanicininSorulariAsync(dto.KullaniciId, Sinirla(dto.SoruIdleri));
        foreach (var s in sorular)
        {
            s.KlasorId = dto.KlasorId;
            s.GuncellenmeTarihi = DateTime.UtcNow;
        }
        await repository.KaydetAsync();
        return new TopluSonuc(sorular.Count, dto.KlasorId == null
            ? $"{sorular.Count} soru klasörden çıkarıldı."
            : $"{sorular.Count} soru klasöre taşındı.");
    }

    /// <summary>Secili sorularin kopyalarini hedef quizin sonuna ekler (secim sirasiyla).</summary>
    public async Task<TopluSonuc?> TopluKopyalaAsync(TopluSoruDto dto)
    {
        if (dto.HedefQuizId == null || await repository.QuizSahibiAsync(dto.HedefQuizId.Value) != dto.KullaniciId
            || !await quizRepository.VarMiAsync(dto.HedefQuizId.Value))
            return null;

        var idler = Sinirla(dto.SoruIdleri);
        var sahipOlunan = (await repository.KullanicininSorulariAsync(dto.KullaniciId, idler)).Select(s => s.Id).ToHashSet();
        var adet = 0;
        foreach (var id in idler.Where(sahipOlunan.Contains))
        {
            if ((await KopyalaAsync(dto.HedefQuizId.Value, id)).Basarili)
                adet++;
        }
        return new TopluSonuc(adet, $"{adet} soru quize kopyalandı.");
    }

    /// <summary>Secili sorulari siler (soft delete).</summary>
    public async Task<TopluSonuc> TopluSilAsync(TopluSoruDto dto)
    {
        var sorular = await repository.KullanicininSorulariAsync(dto.KullaniciId, Sinirla(dto.SoruIdleri));
        foreach (var s in sorular)
            s.SilinmeTarihi = DateTime.UtcNow;
        await repository.KaydetAsync();
        return new TopluSonuc(sorular.Count, $"{sorular.Count} soru silindi.");
    }

    private static List<Guid> Sinirla(List<Guid>? idler) => (idler ?? []).Distinct().Take(TopluEnFazla).ToList();

    /// <summary>Klasor secildiyse quiz sahibinin soru klasoru olmali; hata yoksa null.</summary>
    private async Task<string?> KlasorHatasiAsync(Guid quizId, Guid? klasorId)
    {
        if (klasorId == null)
            return null;
        var sahip = await repository.QuizSahibiAsync(quizId);
        return await repository.KlasorGecerliMiAsync(klasorId, sahip) ? null : "Seçilen klasör bulunamadı.";
    }

    /// <summary>Secenek kurallari; hata yoksa null.</summary>
    public static string? SecenekHatasi(List<SecenekEkleDto> secenekler)
    {
        if (secenekler.Count < EnAzSecenek || secenekler.Count > EnFazlaSecenek)
            return $"Seçenek sayısı {EnAzSecenek}-{EnFazlaSecenek} arasında olmalıdır.";
        if (secenekler.Count(s => s.DogruMu) != 1)
            return "Tam olarak bir doğru seçenek işaretlenmelidir.";
        return null;
    }

    /// <summary>Entity -> DTO. QuizServis de detay ekraninda kullanir.</summary>
    public static SoruDto ToDto(Soru s) => new(
        s.Id,
        s.SoruTuru,
        s.Metin,
        s.Sira,
        s.SureSaniye,
        s.Puan,
        s.Secenekler.OrderBy(sc => sc.Sira)
            .Select(sc => new SecenekDto(sc.Id, sc.Metin, sc.Sira, sc.DogruMu))
            .ToList(),
        s.KlasorId);
}
