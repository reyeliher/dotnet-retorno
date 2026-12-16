using GastosApi;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var gastos = new List<Gasto>();

gastos.Add(new Gasto { Id = 1, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Combustible", Monto = 50.75m, Descripcion = "Diesel" });
gastos.Add(new Gasto { Id = 2, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Herramientas", Monto = 20.00m, Descripcion = "Llave allen" });
gastos.Add(new Gasto { Id = 3, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Partes", Monto = 15.00m, Descripcion = "Luz delantera" });
gastos.Add(new Gasto { Id = 4, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Seguro", Monto = 30.00m, Descripcion = "Seguro" });
gastos.Add(new Gasto { Id = 5, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Combustible", Monto = 100.00m, Descripcion = "Diesel" });

app.MapGet("/gastos", () => gastos);

app.MapGet("/gastos/{Id}", (int id) =>
{
    var gasto = gastos.FirstOrDefault(g => g.Id == id);
    return gasto is null ? Results.NotFound() : Results.Ok(gasto);
});


app.Run();
