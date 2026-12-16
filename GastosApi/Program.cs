using GastosApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();   // antes de builder.Build()
var app = builder.Build();
app.MapOpenApi();                // después de builder.Build()

var gastos = new List<Gasto>();

gastos.Add(new Gasto { Id = 1, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Combustible", Monto = 50.75m, Descripcion = "Diesel" });
gastos.Add(new Gasto { Id = 2, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Herramientas", Monto = 20.00m, Descripcion = "Llave allen" });
gastos.Add(new Gasto { Id = 3, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Partes", Monto = 15.00m, Descripcion = "Luz delantera" });
gastos.Add(new Gasto { Id = 4, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Seguro", Monto = 30.00m, Descripcion = "Seguro" });
gastos.Add(new Gasto { Id = 5, Fecha = DateOnly.FromDateTime(DateTime.Today), Categoria = "Combustible", Monto = 100.00m, Descripcion = "Diesel" });

app.MapGet("/gastos", () => gastos)
.WithTags("Gastos")
.Produces<List<Gasto>>(StatusCodes.Status200OK);

app.MapGet("/gastos/{id}", (int id) =>
{
    var gasto = gastos.FirstOrDefault(g => g.Id == id);
    return gasto is null ? Results.NotFound() : Results.Ok(gasto);
}).WithTags("Gastos")
.Produces<Gasto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.MapPost("/gastos", (Gasto gasto) =>
{
    if (gasto.Monto <= 0 || string.IsNullOrWhiteSpace(gasto.Categoria))
    {
        return Results.BadRequest("Monto debe ser mayor que cero y la categoría es obligatoria.");
    }
        gasto.Id = gastos.Count == 0 ? 1 : gastos.Max(g => g.Id) + 1;
        gastos.Add(gasto);
        return Results.Created($"/gastos/{gasto.Id}", gasto);

   
}).WithTags("Gastos")
.Produces<Gasto>(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest);


app.MapPut("/gastos/{id}", (int id, Gasto updatedGasto) =>
{
    var gasto = gastos.FirstOrDefault(g => g.Id == id);
    if (gasto is null)
    {
        return Results.NotFound();
    }

    if (updatedGasto.Monto <= 0 || string.IsNullOrWhiteSpace(updatedGasto.Categoria))
    {
        return Results.BadRequest("Monto debe ser mayor que cero y la categoría es obligatoria.");
    }


        gasto.Fecha = updatedGasto.Fecha;
        gasto.Categoria = updatedGasto.Categoria;
        gasto.Monto = updatedGasto.Monto;
        gasto.Descripcion = updatedGasto.Descripcion;
        return Results.Ok(gasto);
   
}).WithTags("Gastos")
.Produces<Gasto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status404NotFound);

app.MapDelete("/gastos/{id}", (int id) =>
{
    var gasto = gastos.FirstOrDefault(g => g.Id == id);
    if (gasto is null)
    {
        return Results.NotFound();
    }
    gastos.Remove(gasto);
    return Results.NoContent();
}).WithTags("Gastos")
.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound);



app.Run();
