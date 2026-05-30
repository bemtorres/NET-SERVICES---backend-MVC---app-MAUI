using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Controllers.Api;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Tests.Controllers;

public class PedidosControllerTests
{
    private readonly PedidosController _controller;

    public PedidosControllerTests()
    {
        var data = new TiendaDataService();
        _controller = new PedidosController(data);
    }

    [Fact]
    public void GetAll_ReturnsOk()
    {
        var result = _controller.GetAll();

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void GetPedido_NonExistingCode_ReturnsNotFound()
    {
        var result = _controller.GetPedido("PED-NOEXIST");

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void CrearPedido_EmptyItems_ReturnsBadRequest()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>()
        };

        var result = _controller.CrearPedido(request);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void CrearPedido_NonExistingUser_ReturnsNotFound()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 999,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 1 }
            }
        };

        var result = _controller.CrearPedido(request);

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void CrearPedido_InactiveUser_ReturnsBadRequest()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 4,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 1 }
            }
        };

        var result = _controller.CrearPedido(request);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void CrearPedido_NonExistingProduct_ReturnsNotFound()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-XXXX-XXXX", Cantidad = 1 }
            }
        };

        var result = _controller.CrearPedido(request);

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void CrearPedido_InsufficientStock_ReturnsBadRequest()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 99999 }
            }
        };

        var result = _controller.CrearPedido(request);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void CrearPedido_ValidRequest_ReturnsOk()
    {
        var request = new CrearPedidoRequest
        {
            UsuarioId = 1,
            Items = new List<ItemPedidoRequest>
            {
                new() { CodigoProducto = "PRD-A1F3-7B2C", Cantidad = 1 }
            }
        };

        var result = _controller.CrearPedido(request);

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void PagarPedido_NonExistingOrder_ReturnsNotFound()
    {
        var request = new PagarPedidoRequest { Monto = 100 };

        var result = _controller.PagarPedido("PED-NOEXIST", request);

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }
}
