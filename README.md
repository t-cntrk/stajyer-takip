# Stajyer Alımı ve Evrak Takip Sistemi

Stajyer başvurusundan staj sonu evrak kapanışına kadar tüm süreci yürüten web uygulaması.

## Teknolojiler

- .NET 9 Web API
- PostgreSQL 17 (Docker)
- React

## Çalıştırma

Gerekenler: .NET 9 SDK ve Docker Desktop.

1. `.env.example` dosyasını `.env` adıyla kopyalayın ve şifreyi değiştirin.
2. Veritabanını başlatın: `docker compose up -d`
3. API'yi başlatın: `dotnet run --project backend/StajyerTakip.Api`
4. Kontrol edin: <http://localhost:5080/api/saglik>
