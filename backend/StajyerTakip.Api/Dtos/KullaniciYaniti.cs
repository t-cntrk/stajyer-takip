using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public record KullaniciYaniti(int Id, string Eposta, string Rol, bool EpostaDogrulandi, bool IkiAdimliDogrulama)
{
    public static KullaniciYaniti Olustur(Kullanici kullanici)
    {
        return new KullaniciYaniti(
            kullanici.Id,
            kullanici.Eposta,
            kullanici.Rol.ToString(),
            kullanici.EpostaDogrulandi,
            kullanici.IkiAdimliDogrulama);
    }
}
