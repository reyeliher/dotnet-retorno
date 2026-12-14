namespace Semana1;

using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        List<string> opcion = new List<string> { "1: Agregar un gasto", "2: Listar todos", "3: Mostrar el total","4: Gastos por Categoria", "5: Exportar a CSV","6: Salir" };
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
        gastos.Add(new GastoCombustible { Fecha = DateTime.Today, Categoria = "Combustible", Monto = 120.00m, Descripcion = "Diesel para el camión", Galones = 10.0m, PrecioPorGalon = 12.00m });
        gastos.Add(new GastoMantenimiento { Fecha = DateTime.Today, Categoria = "Mantenimiento", Monto = 210.00m, Descripcion = "Radiador", Taller = "Taller XYZ" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Piezas y partes", Monto = 2300.00m, Descripcion = "Gomas traseras" });
        gastos.Add(new Gasto { Fecha = DateTime.Today, Categoria = "Truck wash", Monto = 80.00m, Descripcion = "Wash" });

       



        foreach (var op in opcion)
        {
            Console.WriteLine(op);
        }
        Console.WriteLine("\n");

        string input = Console.ReadLine() ?? "";

        while (input != "6")
        {
            

            if (input == "1")
            {
                List<string> categorias = new List<string> { "1: Combustible", "2: Mantenimiento", "3: Otros" };
                Console.WriteLine("Seleccione una categoría:");

                foreach (var op in categorias)
                {
                    Console.WriteLine(op);
                }
                Console.WriteLine("\n");

                int categoriaInput = int.TryParse(Console.ReadLine(), out int numero) ? numero : 0;
                switch (categoriaInput)
                {
                    case 1:
                        DateTime fechaCombustible = LeerFecha();
                        string categoriaCombustible = "Combustible";
                        string descripcionCombustible = LeerTexto("Ingrese el tipo de combustible");
                        decimal montoCombustible = LeerMonto("el monto del gasto de combustible");                        
                        decimal precioPorGalon = LeerMonto("el precio por galón");
                        decimal galones = montoCombustible / precioPorGalon;
                        gastos.Add(new GastoCombustible { Fecha = fechaCombustible, Categoria = categoriaCombustible, Monto = montoCombustible, Descripcion = descripcionCombustible, Galones = galones, PrecioPorGalon = precioPorGalon });
                        break;
                    case 2:
                        DateTime fechaMantenimiento = LeerFecha();
                        string categoriaMantenimiento = "Mantenimiento";
                        decimal montoMantenimiento = LeerMonto("el monto del gasto de mantenimiento");
                        string descripcionMantenimiento = LeerTexto("Ingrese una descripción del gasto");
                        string taller = LeerTexto("Ingrese el nombre del taller");
                        gastos.Add(new GastoMantenimiento { Fecha = fechaMantenimiento, Categoria = categoriaMantenimiento, Monto = montoMantenimiento, Descripcion = descripcionMantenimiento });
                        break;
                    case 3:
                        DateTime fechaOtros = LeerFecha();
                        string categoriaOtros = "Otros";
                        decimal montoOtros = LeerMonto("el monto del gasto");
                        string descripcionOtros = LeerTexto("Ingrese una descripción del gasto");
                        gastos.Add(new Gasto { Fecha = fechaOtros, Categoria = categoriaOtros, Monto = montoOtros, Descripcion = descripcionOtros });
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                //DateTime fecha = LeerFecha();
                //string categoria = LeerTexto("Ingrese la categoría del gasto");
                //Decimal monto = LeerMonto();
                //string descripcion = LeerTexto("Ingrese una descripción del gasto");
                //gastos.Add(new Gasto { Fecha = fecha, Categoria = categoria, Monto = monto, Descripcion = descripcion });
            }
            else if (input == "2")
            {
                foreach (var g in gastos)
                {   
                    Console.WriteLine(g.Describir());
                   // Console.WriteLine($"{g.Fecha:d} - {g.Categoria}: ${g.Monto} ({g.Descripcion}) \n");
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
                Console.WriteLine("\n");
            }
            else if (input == "4")
            {
                GastosPorCategoria(gastos);
                Console.WriteLine("\n");
            }
            else if (input == "5")
            {
                List<string> csvLines = new List<string>();
                foreach (var g in gastos)
                {
                    csvLines.Add(g.ToCsv());
                }
                File.WriteAllLines("gastos.csv", csvLines);
                Console.WriteLine(Path.GetFullPath("gastos.csv"));
            }
            foreach (var op in opcion)
            {
                Console.WriteLine(op);
            }

            input = Console.ReadLine() ?? "";
        }


    }

    static void GastosPorCategoria(List<Gasto> gastos)
    {
        var porCategoria = new Dictionary<string, decimal>();

        foreach (var g in gastos)
        {
            if (porCategoria.ContainsKey(g.Categoria))
                porCategoria[g.Categoria] += g.Monto;
            else
                porCategoria[g.Categoria] = g.Monto;
        }

        foreach (var par in porCategoria)
            Console.WriteLine($"{par.Key}: ${par.Value:N2}");
    }

    static DateTime LeerFecha()
    {

        while (true)
        {
            Console.WriteLine("Ingrese la fecha del gasto (dd/MM/yyyy):");
            string textoFecha = Console.ReadLine() ?? "";
            if (DateTime.TryParseExact(textoFecha, "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
            {
                return fecha;
            }
            Console.WriteLine("Fecha inválida. Use dd/MM/yyyy.");
        }
        
    }
    static decimal LeerMonto(string categoria)
    {
        while (true)
        {
            Console.WriteLine($"Ingrese {categoria}:");
            string textoMonto = Console.ReadLine() ?? "";
            if (decimal.TryParse(textoMonto, out decimal monto) && monto > 0)
            {
                return monto;
            }
            Console.WriteLine("Monto inválido. Escriba solo números, por ejemplo 150.50");
        }
    }

    static string LeerTexto(string mensaje)
    {
        Console.WriteLine(mensaje);
        string respuesta = Console.ReadLine() ?? "";
        return respuesta;
    }


}

