using GastosApi;
namespace GastosApi.Tests;

public class ValidadorGastoTests
{
    [Fact]
    public void EsValido_MontoPositivoYCategoria_DevuelveTrue()
    {
        var gasto = new Gasto { Monto = 10m, Categoria = "Combustible" };

        var resultado = ValidadorGasto.EsValido(gasto);

        Assert.True(resultado);
    }

    [Theory]
    [InlineData(0, "Peaje")]
    [InlineData(-5, "Peaje")]
    [InlineData(10, "")]
    [InlineData(10, "   ")]
    public void EsValido_DatosInvalidos_DevuelveFalse(double monto, string categoria)
    {
        var gasto = new Gasto { Monto = (decimal)monto, Categoria = categoria };

        var resultado = ValidadorGasto.EsValido(gasto);

        Assert.False(resultado);
    }
    [Fact]
    public void EsValido_GastoNulo_DevuelveFalse()
    {
        var resultado = ValidadorGasto.EsValido(null!);
        Assert.False(resultado);
    }
}
