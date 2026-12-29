using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class DurumServisi(
    IBasvuruRepository repository,
    IBelgeRepository belgeRepository,
    BildirimServisi bildirimServisi,
    DenetimServisi denetimServisi)
{
    public async Task DurumDegistirAsync(int basvuruId, DurumIstegi istek, int yapanId)
    {
        var basvuru = await BasvuruBulAsync(basvuruId);
        GecisiKontrolEt(basvuru, istek.YeniDurum);

        if (istek.YeniDurum == BasvuruDurumu.KabulEdildi)
        {
            throw new IsKuraliException("Kabul için kesin staj tarihleri girilmelidir.");
        }

        if (istek.YeniDurum == BasvuruDurumu.StajDevamEdiyor && BelgeListesi.EksikVarMi(basvuru.Belgeler))
        {
            throw new IsKuraliException("Zorunlu belgeler tamamlanmadan staj başlatılamaz.");
        }

        if (istek.YeniDurum == BasvuruDurumu.StajTamamlandi)
        {
            if (basvuru.KesinBitis > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new IsKuraliException(
                    $"Staj, bitiş tarihi olan {basvuru.KesinBitis:dd.MM.yyyy} gelmeden tamamlanamaz.");
            }

            basvuru.Rapor ??= new Rapor();
        }

        if (istek.YeniDurum == BasvuruDurumu.Kapandi && KapanisKurallari.Eksikler(basvuru) is { Count: > 0 } eksikler)
        {
            throw new IsKuraliException($"Staj kapatılamaz. Eksikler: {string.Join(", ", eksikler)}.");
        }

        var neden = await NedenBulAsync(istek);

        GecisYap(basvuru, istek.YeniDurum, yapanId, neden, istek.Aciklama);
        await repository.KaydetAsync();
        await bildirimServisi.DurumDegistiAsync(basvuru);
    }

    public async Task KabulEtAsync(int basvuruId, KabulIstegi istek, int yapanId)
    {
        var basvuru = await BasvuruBulAsync(basvuruId);
        GecisiKontrolEt(basvuru, BasvuruDurumu.KabulEdildi);

        var baslangic = istek.KesinBaslangic!.Value;
        var bitis = istek.KesinBitis!.Value;
        var sapmaNedeni = istek.TarihSapmaNedeni?.Trim();
        var aralikDisinda = baslangic < basvuru.EnErkenBaslangic || bitis > basvuru.EnGecBitis;

        KesinTarihleriKontrolEt(baslangic, bitis, istek.KesinIsGunu!.Value);

        if (aralikDisinda && string.IsNullOrEmpty(sapmaNedeni))
        {
            throw new IsKuraliException(
                "Kesin tarihler öğrencinin verdiği aralığın dışında. Devam etmek için nedenini yazın.");
        }

        if (!await repository.PersonelVarMiAsync(istek.EgiticiId!.Value, Rol.EgiticiPersonel))
        {
            throw new IsKuraliException("Seçilen eğitici personel bulunamadı.");
        }

        basvuru.KesinBaslangic = baslangic;
        basvuru.KesinBitis = bitis;
        basvuru.KesinIsGunu = istek.KesinIsGunu;
        basvuru.EgiticiId = istek.EgiticiId;
        basvuru.TarihSapmaNedeni = aralikDisinda ? sapmaNedeni : null;
        basvuru.Belgeler.AddRange(
            BelgeListesi.Olustur(await belgeRepository.TurleriListeleAsync(), basvuru.StajTuru, baslangic));

        denetimServisi.Ekle(
            DenetimIslemi.KesinTarih,
            basvuru.BasvuruNo,
            $"{baslangic:dd.MM.yyyy} - {bitis:dd.MM.yyyy}, {istek.KesinIsGunu} iş günü");

        GecisYap(basvuru, BasvuruDurumu.KabulEdildi, yapanId, neden: null, basvuru.TarihSapmaNedeni);
        await repository.KaydetAsync();
        await bildirimServisi.KabulEdildiAsync(basvuru);
    }

    public async Task MulakataDavetEtAsync(int basvuruId, MulakatIstegi istek)
    {
        var basvuru = await BasvuruBulAsync(basvuruId);

        if (basvuru.Durum != BasvuruDurumu.IncelemeyeAlindi)
        {
            throw new IsKuraliException(
                "Yalnızca incelemedeki başvurular mülakata davet edilebilir.", StatusCodes.Status409Conflict);
        }

        if (istek.Zaman!.Value <= DateTimeOffset.UtcNow)
        {
            throw new IsKuraliException("Mülakat zamanı ileri bir tarih olmalıdır.");
        }

        var mulakat = new Mulakat { Zaman = istek.Zaman.Value.UtcDateTime, Yer = istek.Yer.Trim() };

        basvuru.Mulakatlar.Add(mulakat);
        await repository.KaydetAsync();
        await bildirimServisi.MulakatDavetiAsync(basvuru, mulakat);
    }

    public async Task SorumluAtaAsync(int basvuruId, int? sorumluId)
    {
        var basvuru = await BasvuruBulAsync(basvuruId);

        if (sorumluId is not null && !await repository.PersonelVarMiAsync(sorumluId.Value, Rol.IkYetkilisi))
        {
            throw new IsKuraliException("Seçilen İK yetkilisi bulunamadı.");
        }

        basvuru.SorumluId = sorumluId;
        await repository.KaydetAsync();
    }

    public async Task<List<DurumNedeniYaniti>> NedenleriListeleAsync()
    {
        var nedenler = await repository.NedenleriListeleAsync();

        return nedenler.Select(n => new DurumNedeniYaniti(n.Id, n.Durum, n.Ad)).ToList();
    }

    private async Task<Basvuru> BasvuruBulAsync(int basvuruId)
    {
        return await repository.BulAsync(basvuruId)
            ?? throw new IsKuraliException("Başvuru bulunamadı.", StatusCodes.Status404NotFound);
    }

    private static void GecisiKontrolEt(Basvuru basvuru, BasvuruDurumu yeniDurum)
    {
        if (!DurumKurallari.GecilebilirMi(basvuru.Durum, yeniDurum))
        {
            throw new IsKuraliException(
                $"\"{basvuru.Durum.Ad()}\" durumundaki başvuru \"{yeniDurum.Ad()}\" durumuna geçirilemez.",
                StatusCodes.Status409Conflict);
        }
    }

    private static void KesinTarihleriKontrolEt(DateOnly baslangic, DateOnly bitis, int isGunu)
    {
        if (bitis < baslangic)
        {
            throw new IsKuraliException("Kesin bitiş tarihi başlangıçtan önce olamaz.");
        }

        if (bitis.DayNumber - baslangic.DayNumber > 730)
        {
            throw new IsKuraliException("Tarih aralığı en fazla 2 yıl olabilir.");
        }

        var enFazlaIsGunu = IsGunuHesaplayici.Hesapla(baslangic, bitis);

        if (isGunu > enFazlaIsGunu)
        {
            throw new IsKuraliException($"Kesin tarihler arasında {enFazlaIsGunu} iş günü var.");
        }
    }

    private void GecisYap(
        Basvuru basvuru, BasvuruDurumu yeniDurum, int yapanId, DurumNedeni? neden, string? aciklama)
    {
        basvuru.Gecmis.Add(new DurumGecmisi
        {
            OncekiDurum = basvuru.Durum,
            YeniDurum = yeniDurum,
            Neden = neden,
            Aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim(),
            YapanId = yapanId
        });
        denetimServisi.Ekle(
            DenetimIslemi.DurumGecisi, basvuru.BasvuruNo, $"{basvuru.Durum.Ad()} → {yeniDurum.Ad()}");
        basvuru.Durum = yeniDurum;
    }

    private async Task<DurumNedeni?> NedenBulAsync(DurumIstegi istek)
    {
        if (!DurumKurallari.NedenGerekliMi(istek.YeniDurum))
        {
            return null;
        }

        var neden = istek.NedenId is { } nedenId ? await repository.NedenBulAsync(nedenId) : null;

        if (neden is null || !neden.Aktif || neden.Durum != istek.YeniDurum)
        {
            throw new IsKuraliException("Listeden bir neden seçmelisiniz.");
        }

        return neden;
    }
}
