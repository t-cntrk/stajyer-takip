namespace StajyerTakip.Api.Services;

public interface IEpostaGonderici
{
    Task GonderAsync(string alici, string konu, string metin);
}
