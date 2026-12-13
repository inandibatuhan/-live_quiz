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
        var hata = SecenekHatasi(secenekler);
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
        var hata = SecenekHatasi(yeniSecenekler);
        if (hata != null)
            return SoruSonucu.Hata(hata);

        soru.Metin = dto.Metin.Trim();
        soru.SureSaniye = dto.SureSaniye;
        soru.Puan = dto.Puan;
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
                soru.Secenekler.Add(new Secenek
                {
                    SoruId = soru.Id,
                    Metin = yeniSecenekler[i].Metin.Trim(),
                    DogruMu = yeniSecenekler[i].DogruMu,
                    Sira = i + 1
                });
            }
        }
        foreach (var fazla in mevcut.Skip(yeniSecenekler.Count))
        {
            soru.Secenekler.Remove(fazla);
            await repository.SecenekSilAsync(fazla);
        }

        await repository.KaydetAsync();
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
            .ToList());
}
