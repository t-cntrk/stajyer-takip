using System.ComponentModel.DataAnnotations;

namespace StajyerTakip.Api.Dogrulama;

public class TcKimlikNoAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is null or "" || (value is string metin && GecerliMi(metin));
    }

    public static bool GecerliMi(string metin)
    {
        if (metin.Length != 11 || !metin.All(char.IsAsciiDigit) || metin[0] == '0')
        {
            return false;
        }

        var haneler = metin.Select(karakter => karakter - '0').ToArray();
        var tekler = haneler[0] + haneler[2] + haneler[4] + haneler[6] + haneler[8];
        var ciftler = haneler[1] + haneler[3] + haneler[5] + haneler[7];

        var onuncu = (tekler * 7 - ciftler + 10) % 10;
        var onBirinci = haneler.Take(10).Sum() % 10;

        return haneler[9] == onuncu && haneler[10] == onBirinci;
    }
}
