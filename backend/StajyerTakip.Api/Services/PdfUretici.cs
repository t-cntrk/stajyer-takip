using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace StajyerTakip.Api.Services;

public class PdfUretici : IPdfUretici
{
    public byte[] Olustur(string baslik, string metin)
    {
        var paragraflar = metin.ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

        return Document.Create(belge => belge.Page(sayfa =>
        {
            sayfa.Size(PageSizes.A4);
            sayfa.Margin(2.5f, Unit.Centimetre);
            sayfa.DefaultTextStyle(stil => stil.FontSize(11).LineHeight(1.4f));

            sayfa.Header().PaddingBottom(20).AlignCenter().Text(baslik).FontSize(16).Bold();

            sayfa.Content().Column(sutun =>
            {
                sutun.Spacing(10);

                foreach (var paragraf in paragraflar)
                {
                    sutun.Item().Text(paragraf);
                }

                sutun.Item().PaddingTop(30).Row(satir =>
                {
                    satir.RelativeItem().Text("Firma yetkilisi\nAd soyad:\nİmza:");
                    satir.RelativeItem().Text("Öğrenci\nAd soyad:\nİmza:");
                });
            });

            sayfa.Footer().AlignCenter().Text(yazi =>
            {
                yazi.CurrentPageNumber();
                yazi.Span(" / ");
                yazi.TotalPages();
            });
        })).GeneratePdf();
    }
}
