using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Translator;

internal sealed class TranslationException(string message) : Exception(message);

internal sealed class TranslationService(HttpClient client)
{
    public const int ByteLimit = 500;
    private const string Quota = "MyMemory kullanım sınırına ulaşıldı. Daha sonra tekrar deneyin.";
    private const string BadReply = "Çeviri servisi okunabilir bir sonuç döndürmedi. Yeniden deneyin.";
    private sealed record Response(
        [property: JsonPropertyName("responseData")] TranslationData? Data,
        [property: JsonPropertyName("responseStatus"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] int Status,
        [property: JsonPropertyName("quotaFinished")] bool QuotaFinished);
    private sealed record TranslationData([property: JsonPropertyName("translatedText")] string? Text);

    public async Task<string> TranslateAsync(string input, Language from, Language to, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(input)) throw new TranslationException("Çevirmek için bir kelime veya cümle yazın.");
        if (from.Code == to.Code) throw new TranslationException("Kaynak ve hedef için farklı diller seçin.");
        if (Encoding.UTF8.GetByteCount(input) > ByteLimit)
            throw new TranslationException("Metin 500 baytı aşıyor. Lütfen metni kısaltın.");

        string pair = Uri.EscapeDataString($"{from.Code}|{to.Code}");
        string url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(input)}&langpair={pair}";
        try
        {
            using var response = await client.GetAsync(url, token);
            if (response.StatusCode == HttpStatusCode.TooManyRequests) throw new TranslationException(Quota);
            if (!response.IsSuccessStatusCode)
                throw new TranslationException($"MyMemory isteği tamamlayamadı (HTTP {(int)response.StatusCode}). Daha sonra tekrar deneyin.");
            var json = await response.Content.ReadAsStringAsync(token);
            var result = JsonSerializer.Deserialize<Response>(json);
            if (result == null) throw new TranslationException(BadReply);
            if (result.QuotaFinished || result.Status == 429) throw new TranslationException(Quota);
            if (result.Status != 200) throw new TranslationException("Servis isteği reddetti. Dil çiftini ve metni kontrol edin.");
            if (string.IsNullOrWhiteSpace(result.Data?.Text)) throw new TranslationException(BadReply);
            return WebUtility.HtmlDecode(result.Data.Text);
        }
        catch (HttpRequestException)
        {
            throw new TranslationException("Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edip yeniden deneyin.");
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            throw new TranslationException("İstek zaman aşımına uğradı. Bağlantınızı kontrol edip tekrar deneyin.");
        }
        catch (JsonException) { throw new TranslationException(BadReply); }
    }
}
