var builder = WebApplication.CreateBuilder(args);

// Controller sınıflarını sisteme tanıtır.
builder.Services.AddControllers();

var app = builder.Build();

// Gelen istekleri, adresine göre ilgili controller metoduna yönlendirir.
app.MapControllers();

app.Run();
