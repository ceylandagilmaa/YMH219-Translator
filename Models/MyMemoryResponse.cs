using System.Text.Json.Serialization;

namespace YMH219Translator.Models;

public sealed class MyMemoryResponse
{
    [JsonPropertyName("responseData")]
    public MyMemoryResponseData? ResponseData { get; set; }

    [JsonPropertyName("responseStatus")]
    public object? ResponseStatus { get; set; }

    [JsonPropertyName("responseDetails")]
    public string? ResponseDetails { get; set; }
}

public sealed class MyMemoryResponseData
{
    [JsonPropertyName("translatedText")]
    public string? TranslatedText { get; set; }
}
