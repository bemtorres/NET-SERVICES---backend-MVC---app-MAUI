using TiendaOnlineApp.Services;
using TiendaOnlineApp.ViewModels.Pokemon;

namespace TiendaOnlineApp.Views.Pokemon;

public partial class PokemonDetailPage : ContentPage
{
    private readonly PokemonDetailViewModel _viewModel;

    public PokemonDetailPage(PokemonService service, Models.Pokemon.Pokemon pokemon)
    {
        InitializeComponent();
        _viewModel = new PokemonDetailViewModel(service, pokemon);
        BindingContext = _viewModel;

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private async void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PokemonDetailViewModel.IsPlayingCry) && _viewModel.IsPlayingCry)
        {
            await PlayCryAsync();
        }
    }

    private async Task PlayCryAsync()
    {
        var html = $@"<!DOCTYPE html>
<html>
<body>
<audio id='cry' autoplay>
    <source src='{_viewModel.CryUrl}' type='audio/ogg'>
</audio>
</body>
</html>";

        CryWebView.Source = new HtmlWebViewSource { Html = html };
        CryWebView.IsVisible = true;

        await Task.Delay(3000);

        CryWebView.Source = new HtmlWebViewSource { Html = "<html><body></body></html>" };
        CryWebView.IsVisible = false;
        _viewModel.IsPlayingCry = false;
    }
}
