using System.Net;
using System.Text;
using System.Text.Json;
using System.Globalization;

namespace YMH219_Translator
{
    public class CeviriServisi
    {
        private static readonly HttpClient istemci = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public async Task<string> CevirAsync(string metin, string kaynak, string hedef)
        {
            if (Encoding.UTF8.GetByteCount(metin) > 500)
                throw new ArgumentException("Metin çok uzun (en fazla 500 bayt).");

            string url = "https://api.mymemory.translated.net/get?q="
                         + Uri.EscapeDataString(metin)
                         + "&langpair=" + kaynak + "|" + hedef;

            string json = await istemci.GetStringAsync(url);

            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            if (kok.GetProperty("responseStatus").ToString() != "200")
                throw new InvalidOperationException("Servis çeviriyi yapamadı.");

            string sonuc = "";
            double enIyiPuan = -1;

            if (kok.TryGetProperty("matches", out JsonElement eslesmeler)
                && eslesmeler.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement e in eslesmeler.EnumerateArray())
                {
                    double puan = 0;
                    if (e.TryGetProperty("match", out JsonElement m))
                    {
                        if (m.ValueKind == JsonValueKind.Number)
                            puan = m.GetDouble();
                        else
                            double.TryParse(m.GetString(), NumberStyles.Any,
                                            CultureInfo.InvariantCulture, out puan);
                    }

                    string? ceviri = e.TryGetProperty("translation", out JsonElement t)
                                     ? t.GetString() : null;

                    if (!string.IsNullOrEmpty(ceviri) && puan > enIyiPuan)
                    {
                        enIyiPuan = puan;
                        sonuc = ceviri;
                    }
                }
            }

            if (sonuc == "")
            {
                sonuc = kok.GetProperty("responseData")
                           .GetProperty("translatedText")
                           .GetString() ?? "";
            }

            return WebUtility.HtmlDecode(sonuc);
        }
    }
}