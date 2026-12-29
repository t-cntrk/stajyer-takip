using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Testler;

public class HatirlatmaKurallariTestleri
{
    private static readonly DateOnly Bugun = new(2027, 5, 28);

    [Theory]
    [InlineData(-1, true)]
    [InlineData(3, true)]
    [InlineData(4, false)]
    public void Belge_son_tarihe_uc_gun_kala_hatirlatilir(int kalanGun, bool beklenen)
    {
        var basvuru = BasvuruOlustur(new Belge { SonTarih = Bugun.AddDays(kalanGun) });

        Assert.Equal(beklenen, HatirlatmaKurallari.HatirlatilacakBelgeler(basvuru, Bugun).Count > 0);
    }

    [Fact]
    public void Ayni_belge_ikinci_kez_hatirlatilmaz()
    {
        var basvuru = BasvuruOlustur(new Belge { SonTarih = Bugun, HatirlatmaZamani = DateTime.UtcNow });

        Assert.Empty(HatirlatmaKurallari.HatirlatilacakBelgeler(basvuru, Bugun));
    }

    [Theory]
    [InlineData(6, false)]
    [InlineData(7, true)]
    public void Rapor_staj_bittikten_yedi_gun_sonra_hatirlatilir(int gecenGun, bool beklenen)
    {
        var basvuru = new Basvuru
        {
            Durum = BasvuruDurumu.StajTamamlandi,
            KesinBitis = Bugun.AddDays(-gecenGun),
            Rapor = new Rapor()
        };

        Assert.Equal(beklenen, HatirlatmaKurallari.RaporHatirlatilsinMi(basvuru, Bugun));
    }

    private static Basvuru BasvuruOlustur(Belge belge)
    {
        belge.BelgeTuru = new BelgeTuru { Yon = BelgeYonu.OgrencidenFirmaya };

        return new Basvuru { Durum = BasvuruDurumu.KabulEdildi, Belgeler = [belge] };
    }
}
