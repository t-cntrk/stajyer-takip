using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Testler;

public class KapanisKurallariTestleri
{
    [Fact]
    public void Rapor_teslim_edilmeden_staj_kapatilamaz()
    {
        var basvuru = new Basvuru { Rapor = new Rapor { Durum = RaporDurumu.Imzalandi } };

        Assert.Single(KapanisKurallari.Eksikler(basvuru));
    }

    [Fact]
    public void Talep_edilen_devlet_katkisi_teslim_edilmeden_staj_kapatilamaz()
    {
        var basvuru = new Basvuru
        {
            Rapor = new Rapor { Durum = RaporDurumu.OkulaTeslimEdildi },
            DevletKatkisi = new DevletKatkisi()
        };

        Assert.Single(KapanisKurallari.Eksikler(basvuru));
    }

    [Fact]
    public void Dekontsuz_odeme_kapanisi_engellemez()
    {
        var basvuru = new Basvuru
        {
            Rapor = new Rapor { Durum = RaporDurumu.OkulaTeslimEdildi },
            Odemeler = [new Odeme()]
        };

        Assert.Empty(KapanisKurallari.Eksikler(basvuru));
    }
}
