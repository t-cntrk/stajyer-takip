# Stajyer Alımı ve Evrak Takip Sistemi

Stajyer başvurusundan staj sonu evrak kapanışına kadar tüm süreci yürüten web uygulaması.

## Roller

| Rol | Yapabildikleri |
|---|---|
| Öğrenci | Başvuru yapar, belgelerini ve staj raporunu yükler, durumunu izler |
| İK yetkilisi | Başvuruları yönetir, belge ve ödemeleri takip eder, stajı kapatır |
| Eğitici personel | Kendi stajyerlerinin raporlarını onaylar veya düzeltme ister |
| Yönetici | Kullanıcıları, belge türlerini ve denetim kaydını görür |

## Teknolojiler

- .NET 9 Web API, Entity Framework Core
- PostgreSQL 17
- React ve TypeScript (Vite)
- QuestPDF (Community lisansı)
- Mailpit (e-postaları yakalar)
- Docker

## Docker ile çalıştırma

Gereken: Docker Desktop.

1. `.env.example` dosyasını `.env` adıyla kopyalayın.
2. `.env` içindeki `POSTGRES_PASSWORD` ve `YONETICI_SIFRE` alanlarını doldurun.
3. `SIFRELEME_ANAHTARI` için rastgele bir anahtar üretip `.env` dosyasına yazın (PowerShell):

   ```powershell
   $b = New-Object byte[] 32
   [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
   [Convert]::ToBase64String($b)
   ```

   Anahtar değişirse önceki T.C. kimlik no ve dosyalar okunamaz.

4. Uygulamayı başlatın:

   ```powershell
   docker compose up -d --build
   ```

| Adres | İçerik |
|---|---|
| <http://localhost:8090> | Uygulama |
| <http://localhost:8026> | Gönderilen e-postalar |

Tablolar ve ilk yönetici hesabı kendiliğinden oluşur. E-postalar gerçek adreslere gitmez.

## Geliştirme ortamı

Gerekenler: .NET 9 SDK, Node.js ve Docker Desktop. Önce `.env` dosyasını yukarıdaki gibi hazırlayın.

1. Veritabanını ve Mailpit'i başlatın: `docker compose up -d db mailpit`
2. Gizli bilgileri `.env` dosyasından user-secrets'a aktarın (PowerShell):

   ```powershell
   $ayar = @{}
   Get-Content .env | Where-Object { $_ -match '=' } | ForEach-Object { $ad, $deger = $_ -split '=', 2; $ayar[$ad] = $deger }
   $proje = 'backend/StajyerTakip.Api'
   dotnet user-secrets set "ConnectionStrings:Varsayilan" "Host=localhost;Port=5433;Database=$($ayar.POSTGRES_DB);Username=$($ayar.POSTGRES_USER);Password=$($ayar.POSTGRES_PASSWORD)" --project $proje | Out-Null
   dotnet user-secrets set "IlkYonetici:Eposta" $ayar.YONETICI_EPOSTA --project $proje | Out-Null
   dotnet user-secrets set "IlkYonetici:Sifre" $ayar.YONETICI_SIFRE --project $proje | Out-Null
   dotnet user-secrets set "Sifreleme:Anahtar" $ayar.SIFRELEME_ANAHTARI --project $proje | Out-Null
   ```

3. Tabloları oluşturun:

   ```powershell
   dotnet tool restore
   dotnet ef database update --project backend/StajyerTakip.Api
   ```

4. API'yi başlatın: `dotnet run --project backend/StajyerTakip.Api`
5. İkinci bir terminalde ön yüzü başlatın ve <http://localhost:5173> adresini açın:

   ```powershell
   cd frontend
   npm install
   npm run dev
   ```

## Testler

- Birim testleri: `dotnet test backend`
- Uç noktalar: `postman/Stajyer-Takip-API.postman_collection.json` dosyasını Postman'a aktarın. Önce "Giriş yap" isteğini çalıştırın.

## Ayarlar

`backend/StajyerTakip.Api/appsettings.json` içindeki `Uygulama` bölümü:

| Ayar | Anlamı |
|---|---|
| `FirmaAdi` | Belgelerde görünen firma adı |
| `SaklamaSuresiYil` | Son başvurusu biten öğrencinin verilerinin kaç yıl saklanacağı |

## Yedekleme ve geri yükleme

`yedek` servisi veritabanını ve yüklenen dosyaları günde bir kez `yedekler/` klasörüne yazar, 14 günden eski yedekleri siler. Yedekler kişisel veri içerir. `.env` dosyasındaki şifreleme anahtarını yedeklerden ayrı ve güvenli bir yerde saklayın, anahtar olmadan dosyalar okunamaz.

Geri yüklemek için `TARIH` yerine yedeğin adındaki tarihi yazın:

```powershell
docker compose stop api
docker compose exec yedek pg_restore --clean --if-exists -d stajyer_takip /yedekler/TARIH-veritabani.dump
docker compose run --rm -v ./yedekler:/yedekler --user root --entrypoint tar api -xzf /yedekler/TARIH-dosyalar.tar.gz -C /veri/uploads
docker compose start api
```

## Bilinen eksikler

- HTTPS bu kurulumda yoktur. Canlı ortamda önüne sertifikalı bir sunucu konmalıdır.
- Denetim kayıtları değiştirilemediği için, verileri silinen öğrencinin eski kayıtlardaki e-posta adresi ve dosya adları kalır.
- Sözleşme, kabul formu ve devlet katkısı belgesi metinleri örnektir. Yönetici ekranından değiştirilebilir.
