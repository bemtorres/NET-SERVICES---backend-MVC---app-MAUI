using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TiendaOnlineApp.Models.TiendaOnline;
using TiendaOnlineApp.Services;

namespace TiendaOnlineApp.ViewModels.TiendaOnline;

public class ProductosViewModel : INotifyPropertyChanged
{
    private readonly TiendaService _service;
    private bool _isLoading;
    private string _searchText = string.Empty;

    public ProductosViewModel(TiendaService service)
    {
        _service = service;
        Productos = new ObservableCollection<Producto>();
    }

    public ObservableCollection<Producto> Productos { get; }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public string SearchText
    {
        get => _searchText;
        set { _searchText = value; OnPropertyChanged(); FilterProductos(); }
    }

    private List<Producto> _allProductos = new();

    public async Task LoadProductosAsync()
    {
        IsLoading = true;

        try
        {
            _allProductos = await _service.GetProductosAsync();
            FilterProductos();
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

    private void FilterProductos()
    {
        Productos.Clear();

        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? _allProductos
            : _allProductos.Where(p => p.Nombre.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                      (p.Categoria != null && p.Categoria.Contains(SearchText, StringComparison.OrdinalIgnoreCase)))
                           .ToList();

        foreach (var producto in filtered)
        {
            Productos.Add(producto);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
