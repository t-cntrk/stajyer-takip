using System.Globalization;
using Microsoft.Extensions.Options;
using StajyerTakip.Api.Ayarlar;
using StajyerTakip.Api.Entities;

namespace StajyerTakip.Api.Services;

public class BildirimServisi(
    IEpostaGonderici epostaGonderici,
    IOptions<UygulamaAyarlari> ayarlar,
    ILogger<BildirimServisi> logger)
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly TimeZoneInfo TurkiyeSaati = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    public Task BasvuruAlindiAsync(Basvuru basvuru)
    {
        return GonderAsync(
            basvuru,
            "Başvurunuz alındı",
            $"""
             Staj başvurunuz alındı.

             Tarih aralığı: {TarihYaz(basvuru.EnErkenBaslangic)} - {TarihYaz(basvuru.EnGecBitis)}
             Staj süresi: {basvuru.IstenenIsGunu} iş günü

             Başvurunuzun durumu değiştiğinde size e-posta göndereceğiz.
             """);
    }

    public Task MulakatDavetiAsync(Basvuru basvuru, Mulakat mulakat)
    {
        var zaman = TimeZoneInfo.ConvertTimeFromUtc(mulakat.Zaman, TurkiyeSaati);

        return GonderAsync(
            basvuru,
            "Mülakat daveti",
            $"""
             Staj başvurunuz için sizi mülakata davet ediyoruz.

             Tarih ve saat: {zaman.ToString("d MMMM yyyy dddd, HH:mm", Turkce)}
             Yer veya bağlantı: {mulakat.Yer}
             """);
    }

    public Task KabulEdildiAsync(Basvuru basvuru)
    {
        return GonderAsync(
            basvuru,
            "Staj başvurunuz kabul edildi",
            $"""
             Staj başvurunuz kabul edildi.

             Başlangıç: {TarihYaz(basvuru.KesinBaslangic!.Value)}
             Bitiş: {TarihYaz(basvuru.KesinBitis!.Value)}
             Staj süresi: {basvuru.KesinIsGunu} iş günü
             """);
    }

    public Task DurumDegistiAsync(Basvuru basvuru)
    {
        if (basvuru.Durum == BasvuruDurumu.Reddedildi)
        {
            return GonderAsync(
                basvuru,
                "Staj başvurunuzun sonucu",
                """
                Başvurunuz için teşekkür ederiz. Değerlendirme sonucunda size bu dönem için olumlu yanıt veremiyoruz.

                Eğitim hayatınızda başarılar dileriz.
                """);
        }

        return GonderAsync(
            basvuru,
            $"Başvurunuzun durumu: {basvuru.Durum.Ad()}",
            $"""Başvurunuzun yeni durumu: {basvuru.Durum.Ad()}""");
    }

    private async Task GonderAsync(Basvuru basvuru, string konu, string metin)
    {
        try
        {
            await epostaGonderici.GonderAsync(
                basvuru.Kullanici.Eposta,
                $"{konu} ({basvuru.BasvuruNo})",
                $"""
                 Merhaba {basvuru.Kullanici.Profil!.AdSoyad},

                 {metin}

                 Başvuru numaranız: {basvuru.BasvuruNo}
                 Başvurunuzu görüntülemek için: {ayarlar.Value.WebAdres}
                 """);
        }
        catch (Exception hata)
        {
            logger.LogError(hata, "Bildirim e-postası gönderilemedi. Başvuru: {BasvuruNo}", basvuru.BasvuruNo);
        }
    }

    private static string TarihYaz(DateOnly tarih)
    {
        return tarih.ToString("d MMMM yyyy", Turkce);
    }
}
