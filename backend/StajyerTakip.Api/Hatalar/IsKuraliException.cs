namespace StajyerTakip.Api.Hatalar;

public class IsKuraliException(string mesaj, int durumKodu = StatusCodes.Status400BadRequest) : Exception(mesaj)
{
    public int DurumKodu { get; } = durumKodu;
}
