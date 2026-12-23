namespace StajyerTakip.Api.Dtos;

public record GirisYaniti(bool KodGerekli, string? Jeton, KullaniciYaniti? Kullanici);
