using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TiendaOnline.Controllers.Api;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Tests.Controllers;

public class UsuariosControllerTests
{
    private readonly UsuariosController _controller;

    public UsuariosControllerTests()
    {
        var data = new TiendaDataService();
        var env = new Mock<IWebHostEnvironment>();
        env.Setup(e => e.WebRootPath).Returns(Path.GetTempPath());
        _controller = new UsuariosController(data, env.Object);
    }

    [Fact]
    public void GetAll_ReturnsOkWithUsers()
    {
        var result = _controller.GetAll();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var items = okResult.Value.Should().BeAssignableTo<IEnumerable<Usuario>>().Subject;
        items.Should().HaveCount(24);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsOk()
    {
        var result = _controller.GetById(1);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returned = okResult.Value.Should().BeOfType<Usuario>().Subject;
        returned.Nombre.Should().Be("Carlos");
    }

    [Fact]
    public void GetById_NonExistingId_ReturnsNotFound()
    {
        var result = _controller.GetById(999);

        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public void Delete_ExistingId_ReturnsNoContent()
    {
        var result = _controller.Delete(1);

        result.Should().BeOfType<NoContentResult>();
        _controller.GetById(1).Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public void Delete_NonExistingId_ReturnsNotFound()
    {
        var result = _controller.Delete(999);

        result.Should().BeOfType<NotFoundResult>();
    }
}
