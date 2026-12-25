using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Dtos;

public record DurumNedeniYaniti(int Id, BasvuruDurumu Durum, string Ad);

public record DurumGecmisiYaniti(
    BasvuruDurumu? OncekiDurum,
    BasvuruDurumu YeniDurum,
    string? Neden,
    string? Aciklama,
    string? Yapan,
    DateTime Zaman);
