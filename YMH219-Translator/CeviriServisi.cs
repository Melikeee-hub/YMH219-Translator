using System.Net;
using System.Text;
using System.Text.Json;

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

            string sonuc = kok.GetProperty("responseData")
                              .GetProperty("translatedText")
                              .GetString() ?? "";

            return WebUtility.HtmlDecode(sonuc);
        }
    }
}