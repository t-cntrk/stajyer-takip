namespace StajyerTakip.Api.Entities;

public class Mulakat
{
    public int Id { get; set; }

    public int BasvuruId { get; set; }

    public DateTime Zaman { get; set; }

    public string Yer { get; set; } = "";

    public DateTime OlusturulmaZamani { get; set; } = DateTime.UtcNow;
}
