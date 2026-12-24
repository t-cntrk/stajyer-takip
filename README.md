# Stajyer Alımı ve Evrak Takip Sistemi

Stajyer başvurusundan staj sonu evrak kapanışına kadar tüm süreci yürüten web uygulaması.

## Teknolojiler

- .NET 9 Web API
- PostgreSQL 17 (Docker)
- Mailpit (geliştirme ortamında e-postaları yakalar)
- React ve TypeScript (Vite)

## Çalıştırma

Gerekenler: .NET 9 SDK, Node.js ve Docker Desktop.

1. `.env.example` dosyasını `.env` adıyla kopyalayın ve şifreyi değiştirin.
2. Veritabanını ve Mailpit'i başlatın: `docker compose up -d`
3. Bağlantı bilgisini user-secrets'a kaydedin (PowerShell, şifreyi `.env` dosyasından okur):

   ```powershell
   $sifre = (Get-Content .env) -match '^POSTGRES_PASSWORD=' -replace '^POSTGRES_PASSWORD=', ''
   dotnet user-secrets set "ConnectionStrings:Varsayilan" "Host=localhost;Port=5433;Database=stajyer_takip;Username=stajyer;Password=$sifre" --project backend/StajyerTakip.Api | Out-Null
   ```

4. Tabloları oluşturun:

   ```powershell
   dotnet tool restore
   dotnet ef database update --project backend/StajyerTakip.Api
   ```

5. İlk yönetici hesabının bilgilerini belirleyin. Hesap, API ilk açıldığında oluşturulur:

   ```powershell
   dotnet user-secrets set "IlkYonetici:Eposta" "yonetici@ornek.com" --project backend/StajyerTakip.Api
   dotnet user-secrets set "IlkYonetici:Sifre" "SIFRENIZ" --project backend/StajyerTakip.Api
   ```

6. T.C. kimlik no ve yüklenen dosyaların şifrelenmesi için rastgele bir anahtar oluşturun:

   ```powershell
   $b = New-Object byte[] 32
   [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b)
   dotnet user-secrets set "Sifreleme:Anahtar" ([Convert]::ToBase64String($b)) --project backend/StajyerTakip.Api | Out-Null
   ```

   Bu adımı yalnızca bir kez uygulayın. Anahtar değişirse önceki kayıtlar okunamaz.

7. API'yi başlatın: `dotnet run --project backend/StajyerTakip.Api`
8. İkinci bir terminalde ön yüzü başlatın:

   ```powershell
   cd frontend
   npm install
   npm run dev
   ```

9. Tarayıcıda <http://localhost:5173> adresini açın.

Gönderilen e-postalar gerçek adreslere gitmez, <http://localhost:8026> adresinde görünür.
