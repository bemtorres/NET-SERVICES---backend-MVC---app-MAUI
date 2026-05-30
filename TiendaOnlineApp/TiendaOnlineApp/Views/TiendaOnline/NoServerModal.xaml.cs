namespace TiendaOnlineApp.Views.TiendaOnline;

public partial class NoServerModal : ContentPage
{
    private readonly Action _onRetry;

    public NoServerModal(Action onRetry)
    {
        InitializeComponent();
        _onRetry = onRetry;
    }

    private async void OnRetryClicked(object? sender, EventArgs e)
    {
        _onRetry();
        await Navigation.PopAsync();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
