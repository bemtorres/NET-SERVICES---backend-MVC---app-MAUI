using TiendaOnlineApp.Services;
using TiendaOnlineApp.ViewModels.TiendaOnline;

namespace TiendaOnlineApp.Views.TiendaOnline;

public partial class ProductosPage : ContentPage
{
    private readonly ProductosViewModel _viewModel;

    public ProductosPage(TiendaService service)
    {
        InitializeComponent();
        _viewModel = new ProductosViewModel(service);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadProductosAsync();
    }
}
