using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TiendaOnlineApp.Models.RickAndMorty;
using TiendaOnlineApp.Services;

namespace TiendaOnlineApp.ViewModels.RickAndMorty;

public class CharacterDetailViewModel : INotifyPropertyChanged
{
    private readonly RickAndMortyService _service;

    public Character Character { get; }

    public string Name => Character.Name;
    public string Image => Character.Image;
    public string Status => Character.Status;
    public string Species => Character.Species;
    public string Gender => Character.Gender;
    public Models.RickAndMorty.Location Origin => Character.Origin;
    public Models.RickAndMorty.Location Location => Character.Location;
    public string EpisodeCount => $"{Character.Episode.Count} episodes";

    public Color StatusColor => Character.Status.ToLower() switch
    {
        "alive" => Colors.Green,
        "dead" => Colors.Red,
        _ => Colors.Gray
    };

    public ObservableCollection<Episode> Episodes { get; } = new();

    public CharacterDetailViewModel(RickAndMortyService service, Character character)
    {
        _service = service;
        Character = character;
    }

    public async Task LoadEpisodesAsync()
    {
        foreach (var episodeUrl in Character.Episode.Take(5))
        {
            try
            {
                var episodeId = int.Parse(episodeUrl.Split('/').LastOrDefault() ?? "0");
                var episode = await _service.GetEpisodeAsync(episodeId);
                if (episode != null)
                {
                    Episodes.Add(episode);
                }
            }
            catch
            {
                // Skip failed episode loads
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
