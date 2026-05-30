using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TiendaOnlineApp.Services;

namespace TiendaOnlineApp.ViewModels.Pokemon;

public class PokemonDetailViewModel : INotifyPropertyChanged
{
    private readonly PokemonService _service;
    private bool _isPlayingCry;

    public Models.Pokemon.Pokemon Pokemon { get; }

    public string Name => char.ToUpper(Pokemon.Name[0]) + Pokemon.Name[1..];

    public string Id => $"#{Pokemon.Id:D3}";

    public string ImageUrl => Pokemon.Sprites.Other?.OfficialArtwork?.FrontDefault
        ?? $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{Pokemon.Id}.png";

    public string Height => $"{Pokemon.Height / 10.0:F1} m";

    public string Weight => $"{Pokemon.Weight / 10.0:F1} kg";

    public string Types => string.Join(", ", Pokemon.Types.Select(t => char.ToUpper(t.Type.Name[0]) + t.Type.Name[1..]));

    public string Abilities => string.Join(", ", Pokemon.Abilities.Select(a => char.ToUpper(a.Ability.Name[0]) + a.Ability.Name[1..]));

    public List<StatDisplay> Stats => Pokemon.Stats.Select(s => new StatDisplay
    {
        Name = char.ToUpper(s.Stat.Name[0]) + s.Stat.Name[1..],
        BaseStat = s.BaseStat,
        Progress = s.BaseStat / 255.0
    }).ToList();

    public string CryUrl => Pokemon.Cries.Latest;

    public bool IsPlayingCry
    {
        get => _isPlayingCry;
        set { _isPlayingCry = value; OnPropertyChanged(); }
    }

    public ICommand PlayCryCommand { get; }

    public PokemonDetailViewModel(PokemonService service, Models.Pokemon.Pokemon pokemon)
    {
        _service = service;
        Pokemon = pokemon;
        PlayCryCommand = new Command(() =>
        {
            IsPlayingCry = !IsPlayingCry;
        });
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class StatDisplay
{
    public string Name { get; set; } = string.Empty;
    public int BaseStat { get; set; }
    public double Progress { get; set; }
}
