# Stajyer Alımı ve Evrak Takip Sistemi

Stajyer başvurusundan staj sonu evrak kapanışına kadar tüm süreci yürüten web uygulaması.

## Teknolojiler

- .NET 9 Web API
- PostgreSQL 17 (Docker)
- Mailpit (geliştirme ortamında e-postaları yakalar)
- React

## Çalıştırma

Gerekenler: .NET 9 SDK ve Docker Desktop.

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

5. API'yi başlatın: `dotnet run --project backend/StajyerTakip.Api`
6. Kontrol edin: <http://localhost:5080/api/saglik>

Gönderilen e-postalar gerçek adreslere gitmez, <http://localhost:8026> adresinde görünür.
