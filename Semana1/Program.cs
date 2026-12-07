namespace Semana1;

class Program
{
    static void Main(string[] args)
    {
        var gasto = new Gasto();

        gasto.Fecha = DateTime.Today;
        gasto.Categoria = "Combustible";
        gasto.Monto = 150.50m;
        gasto.Descripcion = "Diesel para el camión";

        Console.WriteLine($"{gasto.Fecha:d} - {gasto.Categoria}: ${gasto.Monto} ({gasto.Descripcion})");
    }
    
}

