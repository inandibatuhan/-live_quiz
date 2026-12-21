using live_quiz.Features.Canli;
using live_quiz.Features.Oturum;
using live_quiz.Features.Oyun;
using live_quiz.Features.Oyun.Dtos;
using live_quiz.Features.Quiz;
using Moq;
// Namespace ile sinif ayni adi tasidigi icin entity'lere takma ad veriyoruz
using OturumEntity = live_quiz.Features.Oturum.Oturum;
using QuizEntity = live_quiz.Features.Quiz.Quiz;
using SecenekEntity = live_quiz.Features.Soru.Secenek;
using SoruEntity = live_quiz.Features.Soru.Soru;

namespace live_quiz.Tests.Features.Oyun;

public class OyunServisTests
{
    private readonly Mock<IOyunRepository> _repo = new();
    private readonly Mock<ICanliBildirim> _bildirim = new();
    private readonly OyunServis _servis;

    /// <summary>Repository'ye eklenen kayitlar burada toplanir (sahte veritabani).</summary>
    private readonly List<OturumSorusu> _eklenenSorular = [];
    private readonly List<OturumCevabi> _eklenenCevaplar = [];

    public OyunServisTests()
    {
        _repo.Setup(r => r.OturumSorusuEkleAsync(It.IsAny<OturumSorusu>()))
            .Callback<OturumSorusu>(_eklenenSorular.Add).Returns(Task.CompletedTask);
        _repo.Setup(r => r.CevapEkleAsync(It.IsAny<OturumCevabi>()))
            .Callback<OturumCevabi>(_eklenenCevaplar.Add).Returns(Task.CompletedTask);
        _servis = new OyunServis(_repo.Object, _bildirim.Object);
    }

    /// <summary>
    /// soruSayisi kadar sorusu olan bir quiz ve onun oturumu. Her sorunun 2 sikki var, 2. sik dogru.
    /// Her soru 10 saniye ve 1000 puan.
    /// </summary>
    private OturumEntity OturumHazirla(int soruSayisi, OturumDurumu durum = OturumDurumu.Lobi,
        PuanlamaTuru puanlama = PuanlamaTuru.Statik, params string[] katilimcilar)
    {
        var quiz = new QuizEntity { Baslik = "Hafta 4" };
        for (var i = 1; i <= soruSayisi; i++)
        {
            var soru = new SoruEntity { QuizId = quiz.Id, Metin = $"Soru {i}", Sira = i, SureSaniye = 10, Puan = 1000 };
            soru.Secenekler.Add(new SecenekEntity { SoruId = soru.Id, Metin = "Yanlis", Sira = 1, DogruMu = false });
            soru.Secenekler.Add(new SecenekEntity { SoruId = soru.Id, Metin = "Dogru", Sira = 2, DogruMu = true });
            quiz.Sorular.Add(soru);
        }

        var oturum = new OturumEntity { QuizId = quiz.Id, Quiz = quiz, Durum = durum, PuanlamaTuru = puanlama };
        foreach (var ad in katilimcilar)
            oturum.Katilimcilar.Add(new OturumKatilimcisi { OturumId = oturum.Id, TakmaAd = ad });

        _repo.Setup(r => r.DetayliGetirAsync(oturum.Id)).ReturnsAsync(oturum);
        return oturum;
    }

    /// <summary>Oturumu SoruAktif yapar ve verilen sorunun saniyeOnce saniye once basladigini varsayar.</summary>
    private OturumSorusu AktifSoruHazirla(OturumEntity oturum, int sira, double saniyeOnce = 0)
    {
        var soru = oturum.Quiz!.Sorular[sira - 1];
        oturum.Durum = OturumDurumu.SoruAktif;
        oturum.AktifSoruSirasi = sira;
        var aktif = new OturumSorusu
        {
            OturumId = oturum.Id, SoruId = soru.Id, Soru = soru, Sira = sira,
            Puan = soru.Puan, SureSaniye = soru.SureSaniye,
            BaslamaZamani = DateTime.UtcNow.AddSeconds(-saniyeOnce)
        };
        _repo.Setup(r => r.AktifSoruyuGetirAsync(oturum.Id)).ReturnsAsync(aktif);
        return aktif;
    }

    private static Guid Dogru(OturumSorusu s) => s.Soru!.Secenekler.First(x => x.DogruMu).Id;
    private static Guid Yanlis(OturumSorusu s) => s.Soru!.Secenekler.First(x => !x.DogruMu).Id;

    // ---------- BaslatAsync ----------

    [Fact]
    public async Task Baslat_LobidekiOturumu_SoruAktifYapar_ve_IlkSoruIcinOturumSorusuAcar()
    {
        var oturum = OturumHazirla(3, katilimcilar: "Ali");

        var durum = await _servis.BaslatAsync(oturum.Id);

        Assert.NotNull(durum);
        Assert.Equal(OturumDurumu.SoruAktif, oturum.Durum);
        Assert.Equal(1, oturum.AktifSoruSirasi);
        Assert.NotNull(oturum.BaslamaTarihi);

        var acilan = Assert.Single(_eklenenSorular);
        Assert.Equal(1, acilan.Sira);
        Assert.Equal(oturum.Quiz!.Sorular[0].Id, acilan.SoruId);
        Assert.Equal(1000, acilan.Puan);          // sorudan kopyalandi
        Assert.Equal(10, acilan.SureSaniye);      // sorudan kopyalandi
        Assert.Null(acilan.BitisZamani);

        // Oyuncuya giden sorunun siklarinda dogru cevap bilgisi yok
        Assert.Equal(2, durum!.AktifSoru!.Secenekler.Count);
        Assert.Equal(3, durum.ToplamSoruSayisi);
        _repo.Verify(r => r.KaydetAsync(), Times.Once);
    }

    [Theory]
    [InlineData(OturumDurumu.SoruAktif)]
    [InlineData(OturumDurumu.Tamamlandi)]
    public async Task Baslat_LobiDisindaysa_HataVerir(OturumDurumu durum)
    {
        var oturum = OturumHazirla(2, durum, katilimcilar: "Ali");

        await Assert.ThrowsAsync<OyunKuraliHatasi>(() => _servis.BaslatAsync(oturum.Id));
        _repo.Verify(r => r.KaydetAsync(), Times.Never);
    }

    [Fact]
    public async Task Baslat_KatilimciYoksa_HataVerir()
    {
        var oturum = OturumHazirla(2);

        await Assert.ThrowsAsync<OyunKuraliHatasi>(() => _servis.BaslatAsync(oturum.Id));
    }

    [Fact]
    public async Task Baslat_OturumYoksa_NullDoner()
    {
        Assert.Null(await _servis.BaslatAsync(Guid.NewGuid()));
    }

    // ---------- CevaplaAsync ----------

    [Fact]
    public async Task Cevapla_Statik_DogruCevapTamPuan_YanlisCevapSifirPuan()
    {
        var oturum = OturumHazirla(1, puanlama: PuanlamaTuru.Statik, katilimcilar: ["Ali", "Veli"]);
        var aktif = AktifSoruHazirla(oturum, 1, saniyeOnce: 7);
        var (ali, veli) = (oturum.Katilimcilar[0], oturum.Katilimcilar[1]);

        var dogru = await _servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = ali.Id, SecenekId = Dogru(aktif) });
        var yanlis = await _servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = veli.Id, SecenekId = Yanlis(aktif) });

        Assert.True(dogru.Basarili);
        Assert.True(dogru.DogruMu);
        Assert.Equal(1000, dogru.KazanilanPuan); // Statik: sure onemli degil, tam puan
        Assert.Equal(1000, ali.ToplamPuan);

        Assert.True(yanlis.Basarili);
        Assert.False(yanlis.DogruMu);
        Assert.Equal(0, yanlis.KazanilanPuan);
        Assert.Equal(0, veli.ToplamPuan);

        Assert.Equal(2, _eklenenCevaplar.Count);
        Assert.All(_eklenenCevaplar, c => Assert.Equal(DegerlendirmeDurumu.Gerekmiyor, c.DegerlendirmeDurumu));
    }

    [Fact]
    public async Task Cevapla_HizaBagli_HizliCevapVeren_YavasCevapVerenden_DahaFazlaPuanAlir()
    {
        var oturum = OturumHazirla(1, puanlama: PuanlamaTuru.HizaBagli, katilimcilar: ["Hizli", "Yavas"]);
        var aktif = AktifSoruHazirla(oturum, 1, saniyeOnce: 1);   // soru 1 sn once basladi
        var (hizli, yavas) = (oturum.Katilimcilar[0], oturum.Katilimcilar[1]);

        var hizliSonuc = await _servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = hizli.Id, SecenekId = Dogru(aktif) });
        aktif.BaslamaZamani = DateTime.UtcNow.AddSeconds(-8);       // ikinci oyuncu 8. saniyede cevapliyor
        var yavasSonuc = await _servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = yavas.Id, SecenekId = Dogru(aktif) });

        Assert.True(hizliSonuc.KazanilanPuan > yavasSonuc.KazanilanPuan);
        Assert.InRange(hizliSonuc.KazanilanPuan, 940, 960);   // ~1000 * (0.5 + 0.5 * 0.9)
        Assert.InRange(yavasSonuc.KazanilanPuan, 590, 610);   // ~1000 * (0.5 + 0.5 * 0.2)
    }

    [Fact]
    public async Task Cevapla_AyniSoruyaIkinciKezCevap_HataDoner_ve_KayitYapilmaz()
    {
        var oturum = OturumHazirla(1, katilimcilar: "Ali");
        var aktif = AktifSoruHazirla(oturum, 1);
        var ali = oturum.Katilimcilar[0];
        ali.ToplamPuan = 1000;
        _repo.Setup(r => r.CevapVerdiMiAsync(aktif.Id, ali.Id)).ReturnsAsync(true);

        var sonuc = await _servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = ali.Id, SecenekId = Dogru(aktif) });

        Assert.False(sonuc.Basarili);
        Assert.Equal(409, sonuc.HataKodu);
        Assert.Equal("Bu soruya zaten cevap verdiniz", sonuc.Mesaj);
        Assert.Empty(_eklenenCevaplar);
        Assert.Equal(1000, ali.ToplamPuan); // puan degismedi
        _repo.Verify(r => r.KaydetAsync(), Times.Never);
    }

    [Fact]
    public async Task Cevapla_BaskaOturumunKatilimcisi_Reddedilir()
    {
        var oturum = OturumHazirla(1, katilimcilar: "Ali");
        var aktif = AktifSoruHazirla(oturum, 1);

        var sonuc = await _servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = Guid.NewGuid(), SecenekId = Dogru(aktif) });

        Assert.False(sonuc.Basarili);
        Assert.Equal(400, sonuc.HataKodu);
        Assert.Empty(_eklenenCevaplar);
    }

    [Fact]
    public async Task Cevapla_OyunBaslamadiysa_Reddedilir()
    {
        var oturum = OturumHazirla(1, katilimcilar: "Ali");

        var sonuc = await _servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = oturum.Katilimcilar[0].Id });

        Assert.False(sonuc.Basarili);
        Assert.Equal(400, sonuc.HataKodu);
    }

    // ---------- SonrakiSoruAsync ----------

    [Fact]
    public async Task SonrakiSoru_AktifSoruyuKapatir_ve_SiradakiSoruyuAcar()
    {
        var oturum = OturumHazirla(3, katilimcilar: "Ali");
        var birinci = AktifSoruHazirla(oturum, 1);

        await _servis.SonrakiSoruAsync(oturum.Id);

        Assert.NotNull(birinci.BitisZamani);
        Assert.Equal(2, oturum.AktifSoruSirasi);
        Assert.Equal(OturumDurumu.SoruAktif, oturum.Durum);
        var ikinci = Assert.Single(_eklenenSorular);
        Assert.Equal(2, ikinci.Sira);
        Assert.Equal(oturum.Quiz!.Sorular[1].Id, ikinci.SoruId);
    }

    [Fact]
    public async Task SonrakiSoru_SonSorudanSonra_OturumTamamlandiOlur()
    {
        var oturum = OturumHazirla(2, katilimcilar: "Ali");
        var son = AktifSoruHazirla(oturum, 2);

        var durum = await _servis.SonrakiSoruAsync(oturum.Id);

        Assert.Equal(OturumDurumu.Tamamlandi, oturum.Durum);
        Assert.NotNull(oturum.BitisTarihi);
        Assert.NotNull(son.BitisZamani);
        Assert.Empty(_eklenenSorular);       // yeni soru acilmadi
        Assert.Null(durum!.AktifSoru);
    }

    [Fact]
    public async Task SonrakiSoru_CiftTiklamada_SoruAtlanmaz()
    {
        var oturum = OturumHazirla(3, katilimcilar: "Ali");
        AktifSoruHazirla(oturum, 2); // ilk tiklama 1 -> 2 gecisini yapmis

        // Ikinci tiklama hala 1. soruyu gordugunu soyluyor: yok sayilmali
        var durum = await _servis.SonrakiSoruAsync(oturum.Id, beklenenSira: 1);

        Assert.Equal(2, oturum.AktifSoruSirasi);
        Assert.Equal(2, durum!.AktifSoruSirasi);
        Assert.Empty(_eklenenSorular);
        _repo.Verify(r => r.KaydetAsync(), Times.Never);
    }

    [Fact]
    public async Task SonrakiSoru_OyunBaslamadiysa_HataVerir()
    {
        var oturum = OturumHazirla(2, katilimcilar: "Ali");

        await Assert.ThrowsAsync<OyunKuraliHatasi>(() => _servis.SonrakiSoruAsync(oturum.Id));
    }

    // ---------- SonuclariGetirAsync ----------

    [Fact]
    public async Task Sonuclar_PuanaGoreSiralar_ve_SoruIstatistikleriniHesaplar()
    {
        var oturum = OturumHazirla(1, OturumDurumu.Tamamlandi, katilimcilar: ["Ali", "Veli", "Can"]);
        var (ali, veli, can) = (oturum.Katilimcilar[0], oturum.Katilimcilar[1], oturum.Katilimcilar[2]);
        ali.ToplamPuan = 500;
        veli.ToplamPuan = 900;

        var soru = oturum.Quiz!.Sorular[0];
        var oturumSorusu = new OturumSorusu { OturumId = oturum.Id, Soru = soru, SoruId = soru.Id, Sira = 1 };
        var dogruSik = soru.Secenekler.First(s => s.DogruMu).Id;
        var yanlisSik = soru.Secenekler.First(s => !s.DogruMu).Id;
        oturumSorusu.Cevaplar.AddRange([
            new OturumCevabi { OturumKatilimcisiId = ali.Id, SecenekId = dogruSik, DogruMu = true },
            new OturumCevabi { OturumKatilimcisiId = veli.Id, SecenekId = dogruSik, DogruMu = true },
            new OturumCevabi { OturumKatilimcisiId = can.Id, SecenekId = yanlisSik, DogruMu = false },
        ]);
        _repo.Setup(r => r.OturumSorulariniCevaplarlaGetirAsync(oturum.Id)).ReturnsAsync([oturumSorusu]);

        var sonuc = await _servis.SonuclariGetirAsync(oturum.Id);

        Assert.NotNull(sonuc);
        Assert.Equal(["Veli", "Ali", "Can"], sonuc!.Siralama.Select(s => s.TakmaAd));
        Assert.Equal([1, 2, 3], sonuc.Siralama.Select(s => s.Sira));
        Assert.Equal(1, sonuc.Siralama[0].DogruSayisi);

        var istatistik = Assert.Single(sonuc.SoruIstatistikleri);
        Assert.Equal(3, istatistik.ToplamCevap);
        Assert.Equal(2, istatistik.DogruSayisi);
        Assert.Equal(67, istatistik.DogruOraniYuzde);           // 2/3 = %66.7 -> 67
        Assert.Equal([1, 2], istatistik.SecenekDagilimi.Select(s => s.SecilmeSayisi)); // Yanlis: 1, Dogru: 2
    }

    // ---------- PuanHesapla ----------

    [Theory]
    [InlineData(PuanlamaTuru.Statik, 0, true, 1000)]
    [InlineData(PuanlamaTuru.Statik, 9000, true, 1000)]
    [InlineData(PuanlamaTuru.Statik, 0, false, 0)]
    [InlineData(PuanlamaTuru.HizaBagli, 0, true, 1000)]      // aninda cevap: tam puan
    [InlineData(PuanlamaTuru.HizaBagli, 5000, true, 750)]    // surenin yarisi
    [InlineData(PuanlamaTuru.HizaBagli, 10000, true, 500)]   // sure sonunda: yarim puan
    [InlineData(PuanlamaTuru.HizaBagli, 15000, true, 500)]   // sure gecse de en az yarim
    [InlineData(PuanlamaTuru.HizaBagli, 1000, false, 0)]
    public void PuanHesapla_Kurallara_Uyar(PuanlamaTuru tur, int cevapSuresiMs, bool dogruMu, int beklenen)
    {
        Assert.Equal(beklenen, OyunServis.PuanHesapla(tur, 1000, 10, cevapSuresiMs, dogruMu));
    }
}
