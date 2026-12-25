namespace StajyerTakip.Api.Entities;

public class DurumNedeni
{
    public int Id { get; set; }

    public BasvuruDurumu Durum { get; set; }

    public string Ad { get; set; } = "";

    public bool Aktif { get; set; } = true;
}
