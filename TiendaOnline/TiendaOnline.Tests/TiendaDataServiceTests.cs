using FluentAssertions;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Tests.Services;

public class TiendaDataServiceTests
{
    private readonly TiendaDataService _data;

    public TiendaDataServiceTests()
    {
        _data = new TiendaDataService();
    }

    // ======================== PRODUCTOS ========================

    [Fact]
    public void GetAllProductos_ReturnsSeededProducts()
    {
        var productos = _data.GetAllProductos();

        productos.Should().HaveCount(24);
    }

    [Fact]
    public void GetProductoById_ExistingId_ReturnsProduct()
    {
        var producto = _data.GetProductoById(1);

        producto.Should().NotBeNull();
        producto!.Codigo.Should().StartWith("PRD-");
    }

    [Fact]
    public void GetProductoById_NonExistingId_ReturnsNull()
    {
        var producto = _data.GetProductoById(999);

        producto.Should().BeNull();
    }

    [Fact]
    public void GetProductoByCodigo_ExistingCode_ReturnsProduct()
    {
        var producto = _data.GetProductoByCodigo("PRD-A1F3-7B2C");

        producto.Should().NotBeNull();
        producto!.Nombre.Should().Be("Laptop HP Pavilion");
    }

    [Fact]
    public void GetProductoByCodigo_NonExistingCode_ReturnsNull()
    {
        var producto = _data.GetProductoByCodigo("PRD-XXXX-XXXX");

        producto.Should().BeNull();
    }

    [Fact]
    public void GetProductoByCodigo_CaseInsensitive_ReturnsProduct()
    {
        var producto = _data.GetProductoByCodigo("prd-a1f3-7b2c");

        producto.Should().NotBeNull();
    }

    [Fact]
    public void AddProducto_GeneratesUniqueCode()
    {
        var newProduct = new Producto
        {
            Nombre = "Test Product",
            Precio = 99.99m,
            Stock = 10
        };

        var result = _data.AddProducto(newProduct);

        result.Codigo.Should().StartWith("PRD-");
        result.Id.Should().Be(25);
        result.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void AddProducto_PreservesProvidedCode()
    {
        var newProduct = new Producto
        {
            Codigo = "PRD-CUSTOM-CODE",
            Nombre = "Custom Code Product",
            Precio = 50m,
            Stock = 5
        };

        var result = _data.AddProducto(newProduct);

        result.Codigo.Should().Be("PRD-CUSTOM-CODE");
    }

    [Fact]
    public void UpdateProducto_ExistingId_ReturnsTrue()
    {
        var producto = new Producto
        {
            Nombre = "Updated Name",
            Descripcion = "Updated",
            Precio = 200m,
            Stock = 50,
            Categoria = "Test"
        };

        var result = _data.UpdateProducto(1, producto);

        result.Should().BeTrue();
        var updated = _data.GetProductoById(1);
        updated!.Nombre.Should().Be("Updated Name");
        updated.Precio.Should().Be(200m);
    }

    [Fact]
    public void UpdateProducto_NonExistingId_ReturnsFalse()
    {
        var producto = new Producto { Nombre = "Test" };

        var result = _data.UpdateProducto(999, producto);

        result.Should().BeFalse();
    }

    [Fact]
    public void DeleteProducto_ExistingId_ReturnsTrue()
    {
        var result = _data.DeleteProducto(1);

        result.Should().BeTrue();
        _data.GetProductoById(1).Should().BeNull();
    }

    [Fact]
    public void DeleteProducto_NonExistingId_ReturnsFalse()
    {
        var result = _data.DeleteProducto(999);

        result.Should().BeFalse();
    }

    [Fact]
    public void ProductoCodigoExists_ReturnsTrueForExistingCode()
    {
        var exists = _data.ProductoCodigoExists("PRD-A1F3-7B2C");

        exists.Should().BeTrue();
    }

    [Fact]
    public void ProductoCodigoExists_ReturnsFalseForNonExistingCode()
    {
        var exists = _data.ProductoCodigoExists("PRD-XXXX-XXXX");

        exists.Should().BeFalse();
    }

    [Fact]
    public void StockSuficiente_ReturnsTrueWhenEnoughStock()
    {
        var result = _data.StockSuficiente("PRD-A1F3-7B2C", 1);

        result.Should().BeTrue();
    }

    [Fact]
    public void StockSuficiente_ReturnsFalseWhenNotEnough()
    {
        var result = _data.StockSuficiente("PRD-A1F3-7B2C", 99999);

        result.Should().BeFalse();
    }

    [Fact]
    public void GenerateCodigoProducto_ReturnsUniqueCode()
    {
        var code1 = _data.GenerateCodigoProducto();
        var code2 = _data.GenerateCodigoProducto();

        code1.Should().StartWith("PRD-");
        code1.Should().NotBe(code2);
    }

    // ======================== USUARIOS ========================

    [Fact]
    public void GetAllUsuarios_ReturnsSeededUsers()
    {
        var usuarios = _data.GetAllUsuarios();

        usuarios.Should().HaveCount(24);
    }

    [Fact]
    public void GetUsuarioById_ExistingId_ReturnsUser()
    {
        var usuario = _data.GetUsuarioById(1);

        usuario.Should().NotBeNull();
        usuario!.Nombre.Should().Be("Carlos");
    }

    [Fact]
    public void GetUsuarioById_NonExistingId_ReturnsNull()
    {
        var usuario = _data.GetUsuarioById(999);

        usuario.Should().BeNull();
    }

    [Fact]
    public void AddUsuario_IncrementsId()
    {
        var newUser = new Usuario
        {
            Nombre = "Test",
            Apellido = "User",
            Email = "test@test.com",
            Telefono = "1234567890",
            Direccion = "Test Address"
        };

        var result = _data.AddUsuario(newUser);

        result.Id.Should().Be(25);
    }

    [Fact]
    public void EmailExists_ReturnsTrueForExistingEmail()
    {
        var exists = _data.EmailExists("carlos.garcia@email.com");

        exists.Should().BeTrue();
    }

    [Fact]
    public void EmailExists_WithExcludeId_ReturnsFalseForSameUser()
    {
        var exists = _data.EmailExists("carlos.garcia@email.com", 1);

        exists.Should().BeFalse();
    }

    [Fact]
    public void EmailExists_ReturnsFalseForNonExistingEmail()
    {
        var exists = _data.EmailExists("nonexistent@email.com");

        exists.Should().BeFalse();
    }

    // ======================== PEDIDOS ========================

    [Fact]
    public void CrearPedido_CreatesOrderWithCorrectTotal()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 2 }
            }
        };

        var pedido = _data.CrearPedido(request, "Carlos Garcia");

        pedido.CodigoPedido.Should().StartWith("PED-");
        pedido.Total.Should().Be(24999.99m * 2);
        pedido.Estado.Should().Be(EstadoPedido.Pendiente);
        pedido.Items.Should().HaveCount(1);
    }

    [Fact]
    public void CrearPedido_DeductsStock()
    {
        var stockBefore = _data.GetProductoById(1)!.Stock;
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 3 }
            }
        };

        _data.CrearPedido(request, "Carlos Garcia");

        var stockAfter = _data.GetProductoById(1)!.Stock;
        stockAfter.Should().Be(stockBefore - 3);
    }

    [Fact]
    public void GetPedidoByCodigo_ExistingCode_ReturnsOrder()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 1 }
            }
        };
        var pedido = _data.CrearPedido(request, "Test");

        var found = _data.GetPedidoByCodigo(pedido.CodigoPedido);

        found.Should().NotBeNull();
        found!.CodigoPedido.Should().Be(pedido.CodigoPedido);
    }

    [Fact]
    public void PagarPedido_CompletePayment_SetsStatusToPaid()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 1 }
            }
        };
        var pedido = _data.CrearPedido(request, "Test");

        var result = _data.PagarPedido(pedido.CodigoPedido, pedido.Total);

        result.Should().NotBeNull();
        result!.Estado.Should().Be("Pagado");
        result.NumeroTransaccion.Should().StartWith("TXN-");
    }

    [Fact]
    public void PagarPedido_PartialPayment_RemainsPending()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 1 }
            }
        };
        var pedido = _data.CrearPedido(request, "Test");

        var result = _data.PagarPedido(pedido.CodigoPedido, 10000);

        result.Should().NotBeNull();
        result!.Estado.Should().Be("Pendiente");
    }

    [Fact]
    public void GetAllPedidos_ReturnsCreatedOrders()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 1 }
            }
        };
        _data.CrearPedido(request, "Test");

        var pedidos = _data.GetAllPedidos();

        pedidos.Should().Contain(p => p.CodigoPedido.StartsWith("PED-"));
    }
}
