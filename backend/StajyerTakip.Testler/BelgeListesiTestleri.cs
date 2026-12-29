using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Testler;

public class BelgeListesiTestleri
{
    private static readonly DateOnly Baslangic = new(2027, 6, 7);

    private static readonly BelgeTuru[] Turler =
    [
        new() { Id = 1, Ad = "Staj sözleşmesi", Zorunlu = true, SonTarihGunu = 7 },
        new() { Id = 2, Ad = "Zorunlu staj belgesi", Zorunlu = true, GecerliStajTuru = StajTuru.Zorunlu },
        new() { Id = 3, Ad = "Gönüllü staj formu", GecerliStajTuru = StajTuru.Gonullu },
        new() { Id = 4, Ad = "Kullanılmayan belge", Aktif = false },
        new() { Id = 5, Ad = "Devlet katkısı belgesi", DevletKatkisi = true }
    ];

    [Theory]
    [InlineData(StajTuru.Zorunlu, new[] { 1, 2 })]
    [InlineData(StajTuru.Gonullu, new[] { 1, 3 })]
    public void Liste_staj_turune_gore_olusur(StajTuru stajTuru, int[] beklenen)
    {
        var belgeler = BelgeListesi.Olustur(Turler, stajTuru, Baslangic);

        Assert.Equal(beklenen, belgeler.Select(b => b.BelgeTuru.Id));
        Assert.All(belgeler, b => Assert.Equal(BelgeDurumu.Bekleniyor, b.Durum));
    }

    [Fact]
    public void Son_tarih_staj_baslangicindan_hesaplanir()
    {
        var belgeler = BelgeListesi.Olustur(Turler, StajTuru.Zorunlu, Baslangic);

        Assert.Equal(new DateOnly(2027, 5, 31), belgeler[0].SonTarih);
        Assert.Null(belgeler[1].SonTarih);
    }

    [Theory]
    [InlineData(BelgeDurumu.Bekleniyor, true)]
    [InlineData(BelgeDurumu.Yuklendi, true)]
    [InlineData(BelgeDurumu.DuzeltmeIstendi, true)]
    [InlineData(BelgeDurumu.Onaylandi, false)]
    [InlineData(BelgeDurumu.Muaf, false)]
    public void Zorunlu_belge_onaylanana_veya_muaf_tutulana_kadar_eksiktir(BelgeDurumu durum, bool beklenen)
    {
        var belge = new Belge { BelgeTuru = new BelgeTuru { Zorunlu = true }, Durum = durum };

        Assert.Equal(beklenen, BelgeListesi.EksikVarMi([belge]));
    }

    [Fact]
    public void Istege_bagli_belge_eksik_sayilmaz()
    {
        var belge = new Belge { BelgeTuru = new BelgeTuru { Zorunlu = false }, Durum = BelgeDurumu.Bekleniyor };

        Assert.False(BelgeListesi.EksikVarMi([belge]));
    }
}
