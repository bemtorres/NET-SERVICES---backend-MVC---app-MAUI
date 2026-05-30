using TiendaOnlineApp.Services;
using TiendaOnlineApp.ViewModels.TiendaOnline;

namespace TiendaOnlineApp.Views.TiendaOnline;

public partial class TiendaMainPage : ContentPage
{
    private readonly TiendaMainViewModel _viewModel;
    private readonly TiendaService _service;

    public TiendaMainPage(TiendaService service)
    {
        InitializeComponent();
        _service = service;
        _viewModel = new TiendaMainViewModel(service);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CheckConnectionAsync();
    }

    private async Task CheckConnectionAsync()
    {
        var connected = await _viewModel.CheckAndLoadAsync();

        if (!connected)
        {
            await Navigation.PushAsync(new NoServerModal(async () => await CheckConnectionAsync()));
        }
    }

    private async void OnProductosTapped(object? sender, TappedEventArgs e)
    {
        if (_viewModel.IsConnected)
        {
            await Navigation.PushAsync(new ProductosPage(_service));
        }
    }

    private async void OnPedidosTapped(object? sender, TappedEventArgs e)
    {
        if (_viewModel.IsConnected)
        {
            await Navigation.PushAsync(new PedidosPage(_service));
        }
    }
}
