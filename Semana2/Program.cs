namespace Semana2;

using System.Net.Http.Json;

class Program
{
    static async Task Main(string[] args)
    {
       
        var todos = await ObtenerTodosAsync();

        MostrarResumen(todos);


    }

    static async Task<List<Todo>> ObtenerTodosAsync()
    {
        using var client = new HttpClient();
        try
        {
            var todoList = await client.GetFromJsonAsync<List<Todo>>("https://jsonplaceholder.typicode.com/todos") ?? new List<Todo>();

            return todoList;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine("Error HTTP: " + ex.Message);
            Console.WriteLine("Código de estado HTTP: " + ex.StatusCode);
            if (ex.InnerException != null)
            {
                Console.WriteLine("Excepción interna: " + ex.InnerException.Message);
            }

            return new List<Todo>();
        }

    }

    static void MostrarResumen(List<Todo> todoList)
    {
        var cantidad = todoList.Count;

        if (cantidad > 0)
        {
            Console.WriteLine($"Cantidad de tareas: {cantidad}");
            var cantidadCompletadas = todoList.Count(t => t.Completed);
            Console.WriteLine($"Cantidad de tareas completadas: {cantidadCompletadas}");

            var cantidadPendientes = todoList.Count(t => !t.Completed);
            Console.WriteLine($"Cantidad de tareas pendientes: {cantidadPendientes}");

            var primeros5 = todoList.Where(t => !t.Completed).Take(5);
            Console.WriteLine("Primeras 5 tareas:");

            foreach (var t in primeros5)
            {
                Console.WriteLine($" - {t.Title}");
            }
        }
        else
        {
            Console.WriteLine("No hay tareas disponibles.");
        }




    }

    class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool Completed { get; set; }
    }
}