namespace StajyerTakip.Api.Services;

public class GunlukIsler(IServiceScopeFactory kapsamFabrikasi, ILogger<GunlukIsler> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var zamanlayici = new PeriodicTimer(TimeSpan.FromDays(1));

        do
        {
            await CalistirAsync<HatirlatmaServisi>(servis => servis.GonderAsync());
            await CalistirAsync<VeriSilmeServisi>(servis => servis.SuresiDolanlariSilAsync());
        }
        while (await zamanlayici.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CalistirAsync<T>(Func<T, Task> islem) where T : notnull
    {
        try
        {
            using var kapsam = kapsamFabrikasi.CreateScope();
            await islem(kapsam.ServiceProvider.GetRequiredService<T>());
        }
        catch (Exception hata)
        {
            logger.LogError(hata, "Günlük iş tamamlanamadı: {Is}", typeof(T).Name);
        }
    }
}
