using System.Text.Json.Serialization;

namespace TiendaOnlineApp.Models.Pokemon;

public class Pokemon
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("weight")]
    public int Weight { get; set; }

    [JsonPropertyName("cries")]
    public PokemonCries Cries { get; set; } = new();

    [JsonPropertyName("types")]
    public List<PokemonTypeSlot> Types { get; set; } = new();

    [JsonPropertyName("stats")]
    public List<PokemonStat> Stats { get; set; } = new();

    [JsonPropertyName("abilities")]
    public List<PokemonAbilitySlot> Abilities { get; set; } = new();

    [JsonPropertyName("sprites")]
    public PokemonSprites Sprites { get; set; } = new();
}

public class PokemonCries
{
    [JsonPropertyName("latest")]
    public string Latest { get; set; } = string.Empty;

    [JsonPropertyName("legacy")]
    public string Legacy { get; set; } = string.Empty;
}

public class PokemonTypeSlot
{
    [JsonPropertyName("slot")]
    public int Slot { get; set; }

    [JsonPropertyName("type")]
    public PokemonType Type { get; set; } = new();
}

public class PokemonType
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class PokemonStat
{
    [JsonPropertyName("base_stat")]
    public int BaseStat { get; set; }

    [JsonPropertyName("stat")]
    public PokemonStatInfo Stat { get; set; } = new();
}

public class PokemonStatInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class PokemonAbilitySlot
{
    [JsonPropertyName("ability")]
    public PokemonAbility Ability { get; set; } = new();
}

public class PokemonAbility
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class PokemonSprites
{
    [JsonPropertyName("other")]
    public PokemonSpritesOther? Other { get; set; }
}

public class PokemonSpritesOther
{
    [JsonPropertyName("official-artwork")]
    public PokemonOfficialArtwork? OfficialArtwork { get; set; }
}

public class PokemonOfficialArtwork
{
    [JsonPropertyName("front_default")]
    public string? FrontDefault { get; set; }
}
