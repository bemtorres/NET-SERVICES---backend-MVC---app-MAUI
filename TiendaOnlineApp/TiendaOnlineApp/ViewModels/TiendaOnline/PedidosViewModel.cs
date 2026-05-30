using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TiendaOnlineApp.Models.TiendaOnline;
using TiendaOnlineApp.Services;

namespace TiendaOnlineApp.ViewModels.TiendaOnline;

public class PedidosViewModel : INotifyPropertyChanged
{
    private readonly TiendaService _service;
    private bool _isLoading;

    public PedidosViewModel(TiendaService service)
    {
        _service = service;
        Pedidos = new ObservableCollection<PedidoResponse>();
    }

    public ObservableCollection<PedidoResponse> Pedidos { get; }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public async Task LoadPedidosAsync()
    {
        IsLoading = true;

        try
        {
            var pedidos = await _service.GetPedidosAsync();
            Pedidos.Clear();
            foreach (var pedido in pedidos)
            {
                Pedidos.Add(pedido);
            }
        }
        catch
        {
            // Connection error handled by parent
        }
        finally
        {
            IsLoading = false;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
