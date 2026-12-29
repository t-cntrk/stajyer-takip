using StajyerTakip.Api.Dtos;
using StajyerTakip.Api.Entities;
using StajyerTakip.Api.Hatalar;
using StajyerTakip.Api.Repositories;

namespace StajyerTakip.Api.Services;

public class BasvuruServisi(
    IBasvuruRepository repository,
    DosyaDeposu dosyaDeposu,
    SifrelemeServisi sifreleme,
    BildirimServisi bildirimServisi,
    DenetimServisi denetimServisi)
{
    private const int EnFazlaSayfaBoyutu = 200;

    public async Task<BasvuruYaniti> BasvurAsync(int kullaniciId, BasvuruIstegi istek)
    {
        var ogrenci = await repository.OgrenciBulAsync(kullaniciId)
            ?? throw new IsKuraliException("Kullanıcı bulunamadı.", StatusCodes.Status404NotFound);

        if (!ogrenci.EpostaDogrulandi)
        {
            throw new IsKuraliException(
                "Başvuru göndermek için önce e-posta adresinizi doğrulayın.", StatusCodes.Status403Forbidden);
        }

        KurallariKontrolEt(istek);

        if (await repository.AktifBasvuruVarMiAsync(kullaniciId))
        {
            throw new IsKuraliException("Devam eden bir başvurunuz var.", StatusCodes.Status409Conflict);
        }

        ProfilGuncelle(ogrenci, istek);

        var basvuru = new Basvuru
        {
            Kullanici = ogrenci,
            StajTuru = istek.StajTuru!.Value,
            IstenenIsGunu = istek.IstenenIsGunu!.Value,
            EnErkenBaslangic = istek.EnErkenBaslangic!.Value,
            EnGecBitis = istek.EnGecBitis!.Value,
            TercihEdilenBirim = istek.TercihEdilenBirim.Trim(),
            OgrenciNotu = istek.OgrenciNotu?.Trim(),
            Durum = BasvuruDurumu.BasvuruAlindi,
            KvkkOnayZamani = DateTime.UtcNow,
            KvkkMetinSurumu = KvkkMetni.Surum,
            Gecmis = [new DurumGecmisi { YeniDurum = BasvuruDurumu.BasvuruAlindi, Yapan = ogrenci }]
        };

        try
        {
            foreach (var dosya in istek.Dosyalar)
            {
                var depolanan = await dosyaDeposu.KaydetAsync(dosya);

                basvuru.Dosyalar.Add(new BasvuruDosyasi
                {
                    Ad = depolanan.Ad,
                    DepoAdi = depolanan.DepoAdi,
                    IcerikTuru = depolanan.IcerikTuru,
                    Boyut = depolanan.Boyut
                });
            }

            repository.Ekle(basvuru);
            await repository.KaydetAsync();
        }
        catch
        {
            basvuru.Dosyalar.ForEach(dosya => dosyaDeposu.Sil(dosya.DepoAdi));
            throw;
        }

        await bildirimServisi.BasvuruAlindiAsync(basvuru);

        return YanitOlustur(basvuru, ogrenci.Rol);
    }

    public async Task<List<BasvuruOzeti>> BenimBasvurularimAsync(int kullaniciId)
    {
        var basvurular = await repository.OgrencininBasvurulariAsync(kullaniciId);

        return basvurular.Select(BasvuruOzeti.Olustur).ToList();
    }

    public async Task<SayfaYaniti<BasvuruKarti>> ListeleAsync(BasvuruFiltresi filtre)
    {
        filtre.Sayfa = Math.Clamp(filtre.Sayfa, 1, 100_000);
        filtre.SayfaBoyutu = Math.Clamp(filtre.SayfaBoyutu, 1, EnFazlaSayfaBoyutu);

        var (basvurular, toplam) = await repository.ListeleAsync(filtre);

        return new SayfaYaniti<BasvuruKarti>(
            toplam, filtre.Sayfa, filtre.SayfaBoyutu, basvurular.Select(BasvuruKarti.Olustur).ToList());
    }

    public async Task<List<StajyerYaniti>> StajyerleriListeleAsync(int egiticiId)
    {
        var stajyerler = await repository.StajyerleriListeleAsync(egiticiId);

        return stajyerler.Select(StajyerYaniti.Olustur).ToList();
    }

    public async Task<List<PersonelYaniti>> PersonelListeleAsync()
    {
        var personel = await repository.PersonelListeleAsync();

        return personel.Select(k => new PersonelYaniti(k.Id, k.Eposta, k.Rol)).ToList();
    }

    public async Task<BasvuruYaniti> GetirAsync(int basvuruId, int kullaniciId, Rol rol)
    {
        return YanitOlustur(await ErisilebilirBasvuruBulAsync(basvuruId, kullaniciId, rol), rol);
    }

    public async Task<(BasvuruDosyasi Dosya, byte[] Icerik)> DosyaGetirAsync(
        int basvuruId, int dosyaId, int kullaniciId, Rol rol)
    {
        var basvuru = await ErisilebilirBasvuruBulAsync(basvuruId, kullaniciId, rol);
        var dosya = rol == Rol.EgiticiPersonel ? null : basvuru.Dosyalar.FirstOrDefault(d => d.Id == dosyaId);

        if (dosya is null)
        {
            throw new IsKuraliException("Dosya bulunamadı.", StatusCodes.Status404NotFound);
        }

        denetimServisi.Ekle(DenetimIslemi.BelgeIndirme, basvuru.BasvuruNo, dosya.Ad);
        await denetimServisi.KaydetAsync();

        return (dosya, await dosyaDeposu.OkuAsync(dosya.DepoAdi));
    }

    private async Task<Basvuru> ErisilebilirBasvuruBulAsync(int basvuruId, int kullaniciId, Rol rol)
    {
        var basvuru = await repository.BulAsync(basvuruId);

        var erisebilir = basvuru is not null && rol switch
        {
            Rol.IkYetkilisi => true,
            Rol.Ogrenci => basvuru.KullaniciId == kullaniciId,
            Rol.EgiticiPersonel => basvuru.EgiticiId == kullaniciId,
            _ => false
        };

        return erisebilir
            ? basvuru!
            : throw new IsKuraliException("Başvuru bulunamadı.", StatusCodes.Status404NotFound);
    }

    private static void KurallariKontrolEt(BasvuruIstegi istek)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Now);
        var baslangic = istek.EnErkenBaslangic!.Value;
        var bitis = istek.EnGecBitis!.Value;

        if (istek.KvkkMetinSurumu != KvkkMetni.Surum)
        {
            throw new IsKuraliException("KVKK metni güncellendi. Lütfen yeni metni okuyup onaylayın.");
        }

        if (istek.DogumTarihi!.Value >= bugun)
        {
            throw new IsKuraliException("Doğum tarihi bugünden önce olmalıdır.");
        }

        if (baslangic < bugun)
        {
            throw new IsKuraliException("En erken başlangıç tarihi bugünden önce olamaz.");
        }

        if (bitis <= baslangic)
        {
            throw new IsKuraliException("En geç bitiş tarihi, en erken başlangıç tarihinden sonra olmalıdır.");
        }

        if (bitis.DayNumber - baslangic.DayNumber > 730)
        {
            throw new IsKuraliException("Tarih aralığı en fazla 2 yıl olabilir.");
        }

        var isGunu = IsGunuHesaplayici.Hesapla(baslangic, bitis);

        if (istek.IstenenIsGunu > isGunu)
        {
            throw new IsKuraliException(
                $"Seçtiğiniz tarih aralığında {isGunu} iş günü var, {istek.IstenenIsGunu} iş günü staj yapılamaz. "
                + "Aralığı genişletin veya süreyi kısaltın.");
        }
    }

    private void ProfilGuncelle(Kullanici ogrenci, BasvuruIstegi istek)
    {
        var profil = ogrenci.Profil ??= new OgrenciProfili();

        profil.AdSoyad = istek.AdSoyad.Trim();
        profil.SifreliTcKimlikNo = sifreleme.MetinSifrele(istek.TcKimlikNo);
        profil.DogumTarihi = istek.DogumTarihi!.Value;
        profil.Telefon = istek.Telefon.Trim();
        profil.Adres = istek.Adres.Trim();
        profil.Universite = istek.Universite.Trim();
        profil.Fakulte = istek.Fakulte.Trim();
        profil.Bolum = istek.Bolum.Trim();
        profil.Sinif = istek.Sinif!.Value;
        profil.OgrenciNo = istek.OgrenciNo.Trim();
        profil.GenelNotOrtalamasi = istek.GenelNotOrtalamasi!.Value;
    }

    private BasvuruYaniti YanitOlustur(Basvuru basvuru, Rol rol)
    {
        var profil = basvuru.Kullanici.Profil!;
        var ikMi = rol == Rol.IkYetkilisi;
        var egiticiMi = rol == Rol.EgiticiPersonel;
        var mulakat = basvuru.Mulakatlar.OrderBy(m => m.OlusturulmaZamani).LastOrDefault();

        return new BasvuruYaniti(
            BasvuruOzeti.Olustur(basvuru),
            profil.AdSoyad,
            egiticiMi ? null : sifreleme.MetinCoz(profil.SifreliTcKimlikNo),
            profil.DogumTarihi,
            profil.Telefon,
            basvuru.Kullanici.Eposta,
            profil.Adres,
            profil.Universite,
            profil.Fakulte,
            profil.Bolum,
            profil.Sinif,
            profil.OgrenciNo,
            profil.GenelNotOrtalamasi,
            basvuru.TercihEdilenBirim,
            basvuru.OgrenciNotu,
            egiticiMi ? [] : basvuru.Dosyalar.Select(d => new BasvuruDosyasiYaniti(d.Id, d.Ad, d.Boyut)).ToList(),
            basvuru.KesinBaslangic is null
                ? null
                : new KabulYaniti(
                    basvuru.KesinBaslangic.Value,
                    basvuru.KesinBitis!.Value,
                    basvuru.KesinIsGunu!.Value,
                    basvuru.Egitici?.Eposta,
                    ikMi ? basvuru.TarihSapmaNedeni : null),
            mulakat is null ? null : new MulakatYaniti(mulakat.Zaman, mulakat.Yer),
            ikMi ? basvuru.SorumluId : null,
            egiticiMi ? [] : basvuru.Belgeler
                .OrderBy(b => b.BelgeTuruId)
                .Select(b => BelgeYaniti.Olustur(b, ikMi))
                .ToList(),
            basvuru.Rapor is null ? null : RaporYaniti.Olustur(basvuru.Rapor),
            egiticiMi || basvuru.DevletKatkisi is null ? null : DevletKatkisiYaniti.Olustur(basvuru.DevletKatkisi),
            ikMi ? basvuru.Odemeler.OrderBy(o => o.Donem).ThenBy(o => o.Id).Select(OdemeYaniti.Olustur).ToList() : [],
            basvuru.Gecmis
                .OrderBy(g => g.Zaman)
                .Select(g => new DurumGecmisiYaniti(
                    g.OncekiDurum,
                    g.YeniDurum,
                    g.Neden?.Ad,
                    ikMi ? g.Aciklama : null,
                    ikMi ? g.Yapan.Eposta : null,
                    g.Zaman))
                .ToList(),
            ikMi ? DurumKurallari.SonrakiDurumlar(basvuru.Durum) : [],
            basvuru.Kullanici.SilinmeZamani);
    }
}
