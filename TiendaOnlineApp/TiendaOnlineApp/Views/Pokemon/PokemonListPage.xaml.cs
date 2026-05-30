using TiendaOnlineApp.Models.Pokemon;
using TiendaOnlineApp.Services;
using TiendaOnlineApp.ViewModels.Pokemon;

namespace TiendaOnlineApp.Views.Pokemon;

public partial class PokemonListPage : ContentPage
{
    private readonly PokemonListViewModel _viewModel;

    public PokemonListPage(PokemonService service)
    {
        InitializeComponent();
        _viewModel = new PokemonListViewModel(service);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPokemonAsync();
    }

    private async void OnPokemonSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is PokemonListItem pokemonItem && sender is CollectionView collectionView)
        {
            var service = Shell.Current.Handler?.MauiContext?.Services.GetRequiredService<PokemonService>();
            if (service != null)
            {
                var pokemon = await service.GetPokemonByNameAsync(pokemonItem.Name);
                if (pokemon != null)
                {
                    var detailPage = new PokemonDetailPage(service, pokemon);
                    await Navigation.PushAsync(detailPage);
                }
            }
            collectionView.SelectedItem = null;
        }
    }

    private async void OnRemainingItemsThresholdReached(object? sender, EventArgs e)
    {
        await _viewModel.LoadMoreAsync();
    }
}
