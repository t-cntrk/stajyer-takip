using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Repositories;

public interface IKullaniciRepository
{
    Task<Kullanici?> EpostaIleBulAsync(string eposta);

    Task<Kullanici?> IdIleBulAsync(int id);

    Task<(List<Kullanici> Kayitlar, int Toplam)> ListeleAsync(Rol? rol, int sayfa, int sayfaBoyutu);

    Task<bool> YoneticiVarMiAsync();

    Task<KullaniciJetonu?> JetonBulAsync(string jetonKarmasi, JetonTuru tur);

    Task JetonlariSilAsync(int kullaniciId);

    Task KullanilmamisJetonlariSilAsync(int kullaniciId, JetonTuru tur);

    void Ekle(Kullanici kullanici);

    void JetonEkle(KullaniciJetonu jeton);

    Task KaydetAsync();
}
