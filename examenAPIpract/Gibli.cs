using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

class GibliData
{
    static HttpClient client = new HttpClient();
    static List<Character> savedCharacters = new List<Character>();

    static async Task<JsonDocument?> GetCharacterAsync(string title)
    {
        try
        {
            var response = await client.GetAsync($"https://ghibliapi.vercel.app/films?title={title}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonDocument.Parse(content);
        }
        catch
        {
            return null;
        }
    }

    static async Task Main(string[] args)
    {
        int opcion = 0;
        while (opcion != 3)
        {
            Console.WriteLine("\n=== Menú de peliculas ===");
            Console.WriteLine("1. Buscar titulo de pelicula");
            Console.WriteLine("2. Listar peliculas guardadas");
            Console.WriteLine("3. Salir");

            Console.WriteLine("Ingrese una opción:");
            string opcionInput = Console.ReadLine()!;
            if (!int.TryParse(opcionInput, out opcion))
            {
                Console.WriteLine("Opción no válida. Por favor ingrese un número.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Dime el nombre de la pelicula que deseas buscar:");
                    string title = Console.ReadLine()!;

                    var character = await GetCharacterAsync(title);

                    if (character != null)
                    {
                        var root = character.RootElement;
                       

                        Console.WriteLine($"\nTitulo: {root[0].GetProperty("title")}");
                        Console.WriteLine($"Descripcion: {root[0].GetProperty("description")}");
                       

                        // Preguntar si guardar
                        Console.WriteLine("Deseas guardar la película en la lista? (s/n)");
                        string respuesta = Console.ReadLine()!;
                        if (respuesta.ToLower() == "s")
                        {
                            var characterObj = new Character
                            {
                                Titulo = root[0].GetProperty("title").GetString()!,
                                Descripcion = root[0].GetProperty("description").GetString()!,
                                
                            };

                            savedCharacters.Add(characterObj);
                            Console.WriteLine("Pelicula guardado en la lista.");
                        }
                        else
                        {
                            Console.WriteLine("No se guardó la pelicula");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Pelicula no encontrada");
                    }
                    break;

                case 2:
                    if (savedCharacters.Count == 0)
                    {
                        Console.WriteLine("No hay peliculas guardadas.");
                    }
                    else
                    {
                        Console.WriteLine("\n=== Mis peliculas ===");
                        foreach (var c in savedCharacters)
                        {
                            Console.WriteLine($"1. {c.Titulo} ({c.Descripcion}");
                        }
                    }
                    break;

                case 3:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }
}

class Character
{
    public string Titulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
    
}
