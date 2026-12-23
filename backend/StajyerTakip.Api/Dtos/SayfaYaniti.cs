namespace StajyerTakip.Api.Dtos;

public record SayfaYaniti<T>(int Toplam, int Sayfa, int SayfaBoyutu, List<T> Kayitlar);
