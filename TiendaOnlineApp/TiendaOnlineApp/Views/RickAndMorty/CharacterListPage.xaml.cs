using TiendaOnlineApp.Models.RickAndMorty;
using TiendaOnlineApp.Services;
using TiendaOnlineApp.ViewModels.RickAndMorty;

namespace TiendaOnlineApp.Views.RickAndMorty;

public partial class CharacterListPage : ContentPage
{
    private readonly CharacterListViewModel _viewModel;

    public CharacterListPage(RickAndMortyService service)
    {
        InitializeComponent();
        _viewModel = new CharacterListViewModel(service);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCharactersAsync();
    }

    private async void OnCharacterSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Character character && sender is CollectionView collectionView)
        {
            var service = Shell.Current.Handler?.MauiContext?.Services.GetRequiredService<RickAndMortyService>();
            if (service != null)
            {
                var detailPage = new CharacterDetailPage(service, character);
                await Navigation.PushAsync(detailPage);
            }
            collectionView.SelectedItem = null;
        }
    }

    private async void OnRemainingItemsThresholdReached(object? sender, EventArgs e)
    {
        await _viewModel.LoadMoreAsync();
    }
}
