namespace Semana1;

class Program
{
    static void Main(string[] args)
    {
        var gasto = new Gasto();
        decimal total = 0m;
        gasto.Fecha = DateTime.Today;
        gasto.Categoria = "Combustible";
        gasto.Monto = 150.50m;
        gasto.Descripcion = "Diesel para el camión";

        var gastos = new List<Gasto>();
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Peaje", Monto = 12.00m, Descripcion = "Peaje autopista" });
        gastos.Add(gasto);
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Materiales", Monto = 90.00m, Descripcion = "Viaje tierra" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Materiales", Monto = 90.00m, Descripcion = "Viaje tierra" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Materiales", Monto = 90.00m, Descripcion = "Viaje tierra" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Seguro", Monto = 1200.00m, Descripcion = "Seguro" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Combustible", Monto = 120.00m, Descripcion = "Diesel para el camión" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Piezas y partes", Monto = 210.00m, Descripcion = "Radiador" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Piezas y partes", Monto = 2300.00m, Descripcion = "Gomas traseras" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Truck wash", Monto = 80.00m, Descripcion = "Wash" });
        //Console.WriteLine($"{gasto.Fecha:d} - {gasto.Categoria}: ${gasto.Monto} ({gasto.Descripcion})");

        foreach (var g in gastos)
        {
            Console.WriteLine($"{g.Fecha:d} - {g.Categoria}: ${g.Monto} ({g.Descripcion})");
            total = total + g.Monto;
        }

        Console.WriteLine($"Total de gastos: ${total}");
    }
    
}

