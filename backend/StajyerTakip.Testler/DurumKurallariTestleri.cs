using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Services;

namespace StajyerTakip.Testler;

public class DurumKurallariTestleri
{
    [Theory]
    [InlineData(BasvuruDurumu.BasvuruAlindi, BasvuruDurumu.IncelemeyeAlindi)]
    [InlineData(BasvuruDurumu.IncelemeyeAlindi, BasvuruDurumu.MulakatYapildi)]
    [InlineData(BasvuruDurumu.IncelemeyeAlindi, BasvuruDurumu.Reddedildi)]
    [InlineData(BasvuruDurumu.MulakatYapildi, BasvuruDurumu.KabulEdildi)]
    [InlineData(BasvuruDurumu.MulakatYapildi, BasvuruDurumu.Reddedildi)]
    [InlineData(BasvuruDurumu.KabulEdildi, BasvuruDurumu.StajDevamEdiyor)]
    [InlineData(BasvuruDurumu.StajDevamEdiyor, BasvuruDurumu.StajTamamlandi)]
    [InlineData(BasvuruDurumu.StajTamamlandi, BasvuruDurumu.Kapandi)]
    public void Izin_verilen_gecis_yapilabilir(BasvuruDurumu mevcut, BasvuruDurumu yeni)
    {
        Assert.True(DurumKurallari.GecilebilirMi(mevcut, yeni));
    }

    [Theory]
    [InlineData(BasvuruDurumu.BasvuruAlindi, BasvuruDurumu.KabulEdildi)]
    [InlineData(BasvuruDurumu.BasvuruAlindi, BasvuruDurumu.Reddedildi)]
    [InlineData(BasvuruDurumu.IncelemeyeAlindi, BasvuruDurumu.KabulEdildi)]
    [InlineData(BasvuruDurumu.KabulEdildi, BasvuruDurumu.Reddedildi)]
    [InlineData(BasvuruDurumu.StajDevamEdiyor, BasvuruDurumu.Kapandi)]
    [InlineData(BasvuruDurumu.StajTamamlandi, BasvuruDurumu.StajDevamEdiyor)]
    public void Izin_verilmeyen_gecis_yapilamaz(BasvuruDurumu mevcut, BasvuruDurumu yeni)
    {
        Assert.False(DurumKurallari.GecilebilirMi(mevcut, yeni));
    }

    [Theory]
    [InlineData(BasvuruDurumu.BasvuruAlindi, true)]
    [InlineData(BasvuruDurumu.IncelemeyeAlindi, true)]
    [InlineData(BasvuruDurumu.MulakatYapildi, true)]
    [InlineData(BasvuruDurumu.KabulEdildi, false)]
    [InlineData(BasvuruDurumu.StajDevamEdiyor, false)]
    public void Ogrenci_yalnizca_kabulden_once_vazgecebilir(BasvuruDurumu mevcut, bool beklenen)
    {
        Assert.Equal(beklenen, DurumKurallari.GecilebilirMi(mevcut, BasvuruDurumu.OgrenciVazgecti));
    }

    [Theory]
    [InlineData(BasvuruDurumu.Kapandi)]
    [InlineData(BasvuruDurumu.Reddedildi)]
    [InlineData(BasvuruDurumu.OgrenciVazgecti)]
    public void Biten_basvurudan_baska_duruma_gecilemez(BasvuruDurumu durum)
    {
        Assert.True(DurumKurallari.BittiMi(durum));
        Assert.Empty(DurumKurallari.SonrakiDurumlar(durum));
    }

    [Theory]
    [InlineData(BasvuruDurumu.Reddedildi, true)]
    [InlineData(BasvuruDurumu.OgrenciVazgecti, true)]
    [InlineData(BasvuruDurumu.KabulEdildi, false)]
    public void Neden_yalnizca_ret_ve_vazgecmede_istenir(BasvuruDurumu yeni, bool beklenen)
    {
        Assert.Equal(beklenen, DurumKurallari.NedenGerekliMi(yeni));
    }
}
