using TiendaOnlineApp.Services;
using TiendaOnlineApp.ViewModels.TiendaOnline;

namespace TiendaOnlineApp.Views.TiendaOnline;

public partial class PedidosPage : ContentPage
{
    private readonly PedidosViewModel _viewModel;

    public PedidosPage(TiendaService service)
    {
        InitializeComponent();
        _viewModel = new PedidosViewModel(service);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPedidosAsync();
    }
}
