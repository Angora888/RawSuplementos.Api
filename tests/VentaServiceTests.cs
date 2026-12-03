using Microsoft.EntityFrameworkCore;
using RawSuplementos.Api.Data;
using RawSuplementos.Api.DTOs;
using RawSuplementos.Api.Services;
using Xunit;

namespace RawSuplementos.Tests;

public class VentaServiceTests
{
    // No database provider is configured: invalid inputs must be rejected
    // before the service attempts any database operation.
    private static ApplicationDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>().Options);

    [Fact]
    public async Task CrearAsync_RejectsEmptyProducts()
    {
        using var context = CreateContext();
        var result = await new VentaService(context).CrearAsync(new CrearVentaDto(), 1, 1);
        Assert.False(result.Ok);
        Assert.Contains("cantidades mayores que cero", result.Error);
        Assert.Null(result.Data);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CrearAsync_RejectsNonPositiveQuantity(int quantity)
    {
        using var context = CreateContext();
        var dto = new CrearVentaDto
        {
            Productos = new() { new() { ProductoId = 1, Cantidad = quantity } }
        };
        var result = await new VentaService(context).CrearAsync(dto, 1, 1);
        Assert.False(result.Ok);
        Assert.Contains("cantidades mayores que cero", result.Error);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task CrearAsync_RejectsNegativeInitialPayment()
    {
        using var context = CreateContext();
        var dto = new CrearVentaDto
        {
            PagoInicial = -1,
            Productos = new() { new() { ProductoId = 1, Cantidad = 1 } }
        };
        var result = await new VentaService(context).CrearAsync(dto, 1, 1);
        Assert.False(result.Ok);
        Assert.Contains("pago inicial no puede ser negativo", result.Error);
        Assert.Null(result.Data);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public async Task RegistrarAbonoAsync_RejectsNonPositiveAmount(int amount)
    {
        using var context = CreateContext();
        var result = await new VentaService(context).RegistrarAbonoAsync(
            1, new RegistrarAbonoDto { Monto = amount }, 1, 1);
        Assert.False(result.Ok);
        Assert.False(result.NotFound);
        Assert.Contains("mayor que cero", result.Error);
        Assert.Null(result.Data);
    }
}
