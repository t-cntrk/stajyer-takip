using System.Net.Mail;
using Microsoft.Extensions.Options;
using StajyerTakip.Api.Ayarlar;

namespace StajyerTakip.Api.Services;

public class SmtpEpostaGonderici(IOptions<EpostaAyarlari> ayarlar) : IEpostaGonderici
{
    public async Task GonderAsync(string alici, string konu, string metin)
    {
        using var istemci = new SmtpClient(ayarlar.Value.Sunucu, ayarlar.Value.Port);
        using var mesaj = new MailMessage(ayarlar.Value.Gonderen, alici, konu, metin);

        await istemci.SendMailAsync(mesaj);
    }
}
