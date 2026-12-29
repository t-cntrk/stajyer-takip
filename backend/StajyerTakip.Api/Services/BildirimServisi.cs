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
        var istenenBelgeler = basvuru.Belgeler
            .Where(b => b.BelgeTuru.Yon == BelgeYonu.OgrencidenFirmaya)
            .Select(b => $"- {b.BelgeTuru.Ad}");

        return GonderAsync(
            basvuru,
            "Staj başvurunuz kabul edildi",
            $"""
             Staj başvurunuz kabul edildi.

             Başlangıç: {TarihYaz(basvuru.KesinBaslangic!.Value)}
             Bitiş: {TarihYaz(basvuru.KesinBitis!.Value)}
             Staj süresi: {basvuru.KesinIsGunu} iş günü

             Sizden istenen belgeler:
             {string.Join('\n', istenenBelgeler)}

             Belgelerinizi başvuru sayfanızdan yükleyebilirsiniz.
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

        if (basvuru.Durum == BasvuruDurumu.StajTamamlandi)
        {
            return GonderAsync(
                basvuru,
                "Stajınız tamamlandı",
                "Stajınız tamamlandı. Staj raporunuzu başvuru sayfanızdan PDF olarak yükleyin.");
        }

        return GonderAsync(
            basvuru,
            $"Başvurunuzun durumu: {basvuru.Durum.Ad()}",
            $"""Başvurunuzun yeni durumu: {basvuru.Durum.Ad()}""");
    }

    public Task BelgeGonderildiAsync(Belge belge)
    {
        return GonderAsync(
            belge.Basvuru,
            $"{belge.BelgeTuru.Ad} imzanızı bekliyor",
            $"""
             "{belge.BelgeTuru.Ad}" belgesi hazır. Başvuru sayfanızdan indirip imzalayın ve imzalı halini yükleyin.
             """);
    }

    public Task BelgeDegerlendirildiAsync(Belge belge)
    {
        var (konu, metin) = belge.Durum switch
        {
            BelgeDurumu.Onaylandi => ("Belgeniz onaylandı", $"\"{belge.BelgeTuru.Ad}\" belgeniz onaylandı."),
            BelgeDurumu.Muaf => ("Belge muafiyeti", $"\"{belge.BelgeTuru.Ad}\" belgesinden muaf tutuldunuz.\n\nNeden: {belge.Aciklama}"),
            _ => ("Belgeniz için düzeltme istendi", $"\"{belge.BelgeTuru.Ad}\" belgenizi düzeltip yeniden yükleyin.\n\nNeden: {belge.Aciklama}")
        };

        return GonderAsync(belge.Basvuru, konu, metin);
    }

    public Task RaporDuzeltmesiIstendiAsync(Rapor rapor)
    {
        return GonderAsync(
            rapor.Basvuru,
            "Staj raporunuz için düzeltme istendi",
            $"Staj raporunuzu düzeltip yeniden yükleyin.\n\nNeden: {rapor.Aciklama}");
    }

    public Task<bool> BelgeHatirlatmasiAsync(Basvuru basvuru, List<Belge> belgeler)
    {
        var liste = belgeler.Select(b => $"- {b.BelgeTuru.Ad}, son tarih {TarihYaz(b.SonTarih!.Value)}");

        return GonderAsync(
            basvuru,
            "Belgeleriniz bekleniyor",
            $"""
             Son teslim tarihi yaklaşan veya geçen belgeleriniz var:
             {string.Join('\n', liste)}

             Belgelerinizi başvuru sayfanızdan yükleyebilirsiniz.
             """);
    }

    public Task<bool> RaporHatirlatmasiAsync(Basvuru basvuru)
    {
        return GonderAsync(
            basvuru,
            "Staj raporunuz bekleniyor",
            "Stajınız tamamlandı ama staj raporunuz henüz yüklenmedi. Raporunuzu başvuru sayfanızdan yükleyin.");
    }

    private async Task<bool> GonderAsync(Basvuru basvuru, string konu, string metin)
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

            return true;
        }
        catch (Exception hata)
        {
            logger.LogError(hata, "Bildirim e-postası gönderilemedi. Başvuru: {BasvuruNo}", basvuru.BasvuruNo);

            return false;
        }
    }

    private static string TarihYaz(DateOnly tarih)
    {
        return tarih.ToString("d MMMM yyyy", Turkce);
    }
}
