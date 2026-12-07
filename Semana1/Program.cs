namespace Semana1;

using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        List<string> opcion = new List<string> { "1: Agregar un gasto", "2: Listar todos", "3: Mostrar el total", "4: Salir" };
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

        //foreach (var g in gastos)
        //{
        //    Console.WriteLine($"{g.Fecha:d} - {g.Categoria}: ${g.Monto} ({g.Descripcion})");
        //    total = total + g.Monto;
        //}

        //Console.WriteLine($"Total de gastos: ${total}");

        

        foreach (var op in opcion)
        {
            Console.WriteLine(op);
        }

        string input = Console.ReadLine() ?? "";

        while (input != "4")
        {
            

            if (input == "1")
            {
                DateTime fecha;
                while (true)
                {
                    Console.WriteLine("Ingrese la fecha del gasto (dd/MM/yyyy):");
                    string textoFecha = Console.ReadLine() ?? "";
                    if (DateTime.TryParseExact(textoFecha, "dd/MM/yyyy",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
                    {
                        break;
                    }
                    Console.WriteLine("Fecha inválida. Use dd/MM/yyyy.");
                }
                Console.WriteLine("Ingrese la categoría del gasto:");
                string categoria = Console.ReadLine() ?? "";
              
                Decimal monto;
                while (true)
                {
                    Console.WriteLine("Ingrese el monto del gasto:");
                    string textoMonto = Console.ReadLine() ?? "";
                    if (decimal.TryParse(textoMonto, out monto))
                    {
                        break;
                    }
                    Console.WriteLine("Monto inválido. Escriba solo números, por ejemplo 150.50");
                }
               
                Console.WriteLine("Ingrese una descripción del gasto:");
                string descripcion = Console.ReadLine() ?? "" ;
                gastos.Add(new Gasto { Fecha = fecha, Categoria = categoria, Monto = monto, Descripcion = descripcion });
            }
            else if (input == "2")
            {
                foreach (var g in gastos)
                {
                    Console.WriteLine($"{g.Fecha:d} - {g.Categoria}: ${g.Monto} ({g.Descripcion})");
                }
            }
            else if (input == "3")
            {
                total = 0m;
                foreach (var g in gastos)
                {
                    total += g.Monto;
                }
                Console.WriteLine($"Total de gastos: ${total}");
            }

            foreach (var op in opcion)
            {
                Console.WriteLine(op);
            }

            input = Console.ReadLine() ?? "";
        }
    }
    
}

