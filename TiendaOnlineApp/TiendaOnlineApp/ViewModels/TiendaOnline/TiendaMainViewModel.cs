using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TiendaOnlineApp.Models.TiendaOnline;
using TiendaOnlineApp.Services;

namespace TiendaOnlineApp.ViewModels.TiendaOnline;

public class TiendaMainViewModel : INotifyPropertyChanged
{
    private readonly TiendaService _service;
    private bool _isLoading;
    private bool _isConnected;
    private int _totalProductos;
    private int _totalUsuarios;
    private int _totalPedidos;

    public TiendaMainViewModel(TiendaService service)
    {
        _service = service;
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public bool IsConnected
    {
        get => _isConnected;
        set { _isConnected = value; OnPropertyChanged(); }
    }

    public int TotalProductos
    {
        get => _totalProductos;
        set { _totalProductos = value; OnPropertyChanged(); }
    }

    public int TotalUsuarios
    {
        get => _totalUsuarios;
        set { _totalUsuarios = value; OnPropertyChanged(); }
    }

    public int TotalPedidos
    {
        get => _totalPedidos;
        set { _totalPedidos = value; OnPropertyChanged(); }
    }

    public async Task<bool> CheckAndLoadAsync()
    {
        IsConnected = await _service.CheckConnectionAsync();

        if (!IsConnected) return false;

        IsLoading = true;

        try
        {
            var productos = await _service.GetProductosAsync();
            var usuarios = await _service.GetUsuariosAsync();
            var pedidos = await _service.GetPedidosAsync();

            TotalProductos = productos.Count;
            TotalUsuarios = usuarios.Count;
            TotalPedidos = pedidos.Count;
        }
        catch
        {
            IsConnected = false;
        }
        finally
        {
            IsLoading = false;
        }

        return IsConnected;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
