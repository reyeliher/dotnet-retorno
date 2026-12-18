using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GastosApi.Tests;

public class GastosApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public GastosApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetGastos_Devuelve200()
    {
        var response = await _client.GetAsync("/gastos");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    [Fact]

    public async Task GetGastoPorId_NoExiste_Devuelve404()
    { 
        var response = await _client.GetAsync("/gastos/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task PostGasto_Monto_Negativo()
    {
        var gasto = new Gasto { Monto = -5m, Categoria = "Peaje" };
        var response = await _client.PostAsJsonAsync("/gastos", gasto);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PutGasto_Categoria_Vacia()
    {
        var gasto = new Gasto { Monto = 10m, Categoria = "" };
        var response = await _client.PutAsJsonAsync("/gastos/1", gasto);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}