using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TiendaOnlineApp.Models.TiendaOnline;

namespace TiendaOnlineApp.Services;

public class TiendaService
{
    private readonly HttpClient _httpClient;
    private bool _isConnected;

    public bool IsConnected => _isConnected;

    public TiendaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> CheckConnectionAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/Productos");
            _isConnected = response.IsSuccessStatusCode;
            return _isConnected;
        }
        catch
        {
            _isConnected = false;
            return false;
        }
    }

    public async Task<List<Producto>> GetProductosAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Producto>>("api/Productos")
            ?? new List<Producto>();
    }

    public async Task<Producto?> GetProductoAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Producto>($"api/Productos/{id}");
    }

    public async Task<List<Usuario>> GetUsuariosAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Usuario>>("api/Usuarios")
            ?? new List<Usuario>();
    }

    public async Task<Usuario?> GetUsuarioAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Usuario>($"api/Usuarios/{id}");
    }

    public async Task<List<PedidoResponse>> GetPedidosAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<PedidoResponse>>("api/Pedidos")
            ?? new List<PedidoResponse>();
    }

    public async Task<PedidoResponse?> GetPedidoAsync(string codigoPedido)
    {
        return await _httpClient.GetFromJsonAsync<PedidoResponse>($"api/Pedidos/{codigoPedido}");
    }

    public async Task<(bool Success, string Message, PedidoResponse? Pedido)> CrearPedidoAsync(CrearPedidoRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Pedidos", request);
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;
                var pedido = JsonSerializer.Deserialize<PedidoResponse>(root.GetProperty("pedido").GetRawText());
                return (true, root.TryGetProperty("message", out var msg) ? msg.GetString() ?? "Pedido creado" : "Pedido creado", pedido);
            }

            return (false, content, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message, null);
        }
    }

    public async Task<(bool Success, string Message, PagoResponse? Pago)> PagarPedidoAsync(string codigoPedido, decimal monto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"api/Pedidos/{codigoPedido}/pagar", new PagarPedidoRequest { Monto = monto });
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var pago = JsonSerializer.Deserialize<PagoResponse>(content);
                return (true, pago?.Mensaje ?? "Pago procesado", pago);
            }

            return (false, content, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message, null);
        }
    }
}
