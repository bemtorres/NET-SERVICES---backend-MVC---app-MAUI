using TiendaOnlineApp.Models.RickAndMorty;
using TiendaOnlineApp.Services;
using TiendaOnlineApp.ViewModels.RickAndMorty;

namespace TiendaOnlineApp.Views.RickAndMorty;

public partial class CharacterDetailPage : ContentPage
{
    private readonly CharacterDetailViewModel _viewModel;

    public CharacterDetailPage(RickAndMortyService service, Character character)
    {
        InitializeComponent();
        _viewModel = new CharacterDetailViewModel(service, character);
        BindingContext = _viewModel;

        _ = LoadEpisodesAsync();
    }

    private async Task LoadEpisodesAsync()
    {
        await _viewModel.LoadEpisodesAsync();
    }
}
