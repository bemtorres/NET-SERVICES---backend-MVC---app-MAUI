using System.Text.Json.Serialization;

namespace TiendaOnlineApp.Models.RickAndMorty;

public class Location
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}
