using live_quiz.Features.Canli;
using live_quiz.Features.Oturum;
using live_quiz.Features.Quiz;
using OturumEntity = live_quiz.Features.Oturum.Oturum;

namespace live_quiz.Tests.Features.Canli;

public class CanliPuanlamaTests
{
    [Fact]
    public void YanlisCevap_SifirPuan()
        => Assert.Equal(0, CanliServis.PuanHesapla(PuanlamaTuru.HizaBagli, 1000, 20, 100, dogruMu: false));

    [Theory]
    [InlineData(0)]
    [InlineData(19_000)]
    public void Statik_DogruCevap_SureFarketmezTamPuan(int gecenMs)
        => Assert.Equal(1000, CanliServis.PuanHesapla(PuanlamaTuru.Statik, 1000, 20, gecenMs, true));

    [Theory]
    [InlineData(0, 1000)]       // aninda: tam puan
    [InlineData(10_000, 750)]   // yari surede: %75
    [InlineData(20_000, 500)]   // sure sonunda: yarim puan
    [InlineData(25_000, 500)]   // ek sure icinde: yarimdan asagi dusmez
    public void HizaBagli_HizliCevapDahaCokPuan(int gecenMs, int beklenen)
        => Assert.Equal(beklenen, CanliServis.PuanHesapla(PuanlamaTuru.HizaBagli, 1000, 20, gecenMs, true));

    [Fact]
    public void Siralama_EsitPuanlilarAyniSirayiAlir()
    {
        var t = DateTime.UtcNow;
        var liste = CanliServis.Siralama(
        [
            new OturumKatilimcisi { TakmaAd = "Ali", ToplamPuan = 500, OlusturulmaTarihi = t },
            new OturumKatilimcisi { TakmaAd = "Ayse", ToplamPuan = 900, OlusturulmaTarihi = t },
            new OturumKatilimcisi { TakmaAd = "Can", ToplamPuan = 500, OlusturulmaTarihi = t.AddSeconds(1) },
            new OturumKatilimcisi { TakmaAd = "Deniz", ToplamPuan = 100, OlusturulmaTarihi = t }
        ]);

        Assert.Equal(["Ayse", "Ali", "Can", "Deniz"], liste.Select(s => s.TakmaAd));
        Assert.Equal([1, 2, 2, 4], liste.Select(s => s.Sira));
    }

    [Fact]
    public void KalanMs_SoruDisindaSifir_SoruIcindeGeriSayar()
    {
        var simdi = DateTime.UtcNow;
        var oturum = new OturumEntity { Durum = OturumDurumu.SoruAktif, SoruBaslangic = simdi.AddSeconds(-5) };
        Assert.InRange(CanliServis.KalanMs(oturum, 20, simdi), 14_900, 15_000);

        oturum.Durum = OturumDurumu.SoruSonucu;
        Assert.Equal(0, CanliServis.KalanMs(oturum, 20, simdi));
    }
}
