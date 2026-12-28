namespace StajyerTakip.Api.Services;

public interface IPdfUretici
{
    byte[] Olustur(string baslik, string metin);
}
