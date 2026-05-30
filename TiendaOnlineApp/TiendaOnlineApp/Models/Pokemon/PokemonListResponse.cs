using System.Text.Json.Serialization;

namespace TiendaOnlineApp.Models.Pokemon;

public class PokemonListResponse
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("results")]
    public List<PokemonListItem> Results { get; set; } = new();
}

public class PokemonListItem
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    public int Id => int.TryParse(Url.Split('/').Where(s => !string.IsNullOrEmpty(s)).LastOrDefault(), out var id) ? id : 0;

    public string ImageUrl => $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{Id}.png";
}
