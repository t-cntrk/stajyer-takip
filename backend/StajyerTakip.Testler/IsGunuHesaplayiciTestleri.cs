using StajyerTakip.Api.Services;

namespace StajyerTakip.Testler;

public class IsGunuHesaplayiciTestleri
{
    [Theory]
    [InlineData("2026-12-28", "2026-12-28", 1)]
    [InlineData("2026-12-26", "2026-12-27", 0)]
    [InlineData("2026-12-21", "2026-12-27", 5)]
    [InlineData("2026-12-25", "2026-12-28", 2)]
    [InlineData("2027-06-07", "2027-07-02", 20)]
    [InlineData("2026-12-28", "2026-12-21", 0)]
    public void Hafta_sonlari_sayilmaz(string baslangic, string bitis, int beklenen)
    {
        Assert.Equal(beklenen, IsGunuHesaplayici.Hesapla(DateOnly.Parse(baslangic), DateOnly.Parse(bitis)));
    }
}
