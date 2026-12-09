using System.Net.Http;
using System.Text.Json;
using YMH219Translator.Models;

namespace YMH219Translator.Services;

public sealed class CeviriServisi
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<string> CevirAsync(string metin, string kaynakDilKodu, string hedefDilKodu, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Çevrilecek metin boş olamaz.", nameof(metin));

        if (string.IsNullOrWhiteSpace(kaynakDilKodu) || string.IsNullOrWhiteSpace(hedefDilKodu))
            throw new ArgumentException("Kaynak ve hedef dil seçilmelidir.");

        if (kaynakDilKodu.Equals(hedefDilKodu, StringComparison.OrdinalIgnoreCase))
            return metin;

        string encodedText = Uri.EscapeDataString(metin.Trim());
        string langPair = Uri.EscapeDataString($"{kaynakDilKodu}|{hedefDilKodu}");
        string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={langPair}";

        try
        {
            using HttpResponseMessage response = await HttpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            MyMemoryResponse? result = JsonSerializer.Deserialize<MyMemoryResponse>(json);

            string? translated = result?.ResponseData?.TranslatedText;
            if (string.IsNullOrWhiteSpace(translated))
                throw new InvalidOperationException("Çeviri servisinden geçerli bir yanıt alınamadı.");

            return translated;
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("İnternet bağlantısı veya çeviri servisine erişim hatası oluştu.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new InvalidOperationException("Çeviri isteği zaman aşımına uğradı. Lütfen tekrar deneyin.", ex);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("Servisten dönen yanıt işlenirken hata oluştu.", ex);
        }
    }
}
