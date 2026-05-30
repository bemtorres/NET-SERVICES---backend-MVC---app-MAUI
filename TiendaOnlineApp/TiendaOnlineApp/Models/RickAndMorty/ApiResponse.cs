using System.Text.Json.Serialization;

namespace TiendaOnlineApp.Models.RickAndMorty;

public class ApiResponse<T>
{
    [JsonPropertyName("info")]
    public PageInfo Info { get; set; } = new();

    [JsonPropertyName("results")]
    public List<T> Results { get; set; } = new();
}

public class PageInfo
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("pages")]
    public int Pages { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("prev")]
    public string? Prev { get; set; }
}
