using GastosApi;
namespace GastosApi.Tests;

public class ValidadorGastoTests
{
    [Fact]
    public void EsValido_MontoCero_DevuelveFalse()
    {
        // 1. Preparar: creo un gasto con monto 0
        var gasto = new Gasto { Monto = 0m, Categoria = "Peaje" };

        // 2. Ejecutar: llamo al código que quiero probar
        var resultado = ValidadorGasto.EsValido(gasto);

        // 3. Comprobar: lo que esperaba es que diera false
        Assert.False(resultado);
    }
    [Fact]
    public void EsValido_MontoPositivoYCategoria_DevuelveTrue()
    {
        var gasto = new Gasto { Monto = 10m, Categoria = "Combustible" };

        var resultado = ValidadorGasto.EsValido(gasto);

        Assert.True(resultado);
    }

    [Fact]
    public void EsValido_MontoNegativo_DevuelveFalse()
    {
        var gasto = new Gasto { Monto = -5m, Categoria = "Seguro" };

        var resultado = ValidadorGasto.EsValido(gasto);

        Assert.False(resultado);
    }

    [Fact]
    public void EsValido_CategoriaVacia()
    { 
        var gasto = new Gasto { Monto = 15m, Categoria = "" };

        var resultado = ValidadorGasto.EsValido(gasto);

        Assert.False(resultado);
    }
}
