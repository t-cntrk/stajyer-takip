namespace StajyerTakip.Api.Services;

public static class IsGunuHesaplayici
{
    public static int Hesapla(DateOnly baslangic, DateOnly bitis)
    {
        var isGunu = 0;

        for (var gun = baslangic; gun <= bitis; gun = gun.AddDays(1))
        {
            if (gun.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                isGunu++;
            }
        }

        return isGunu;
    }
}
