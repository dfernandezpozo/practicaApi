
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

class UniData
{
    static HttpClient client = new HttpClient();
    static List<Character> savedCharacters = new List<Character>();

    static async Task<JsonDocument?> GetCharacterAsync(string name)
    {
        try
        {
            var response = await client.GetAsync($"http://universities.hipolabs.com/search?name={name}");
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
            Console.WriteLine("\n=== Menú de universidades ===");
            Console.WriteLine("1. Buscar nombre de universidad");
            Console.WriteLine("2. Listar universidades guardadas");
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
                    Console.WriteLine("Dime el nombre de la universidad que deseas buscar:");
                    string title = Console.ReadLine()!;

                    var character = await GetCharacterAsync(title);

                    if (character != null)
                    {
                        var root = character.RootElement;
                       

                        Console.WriteLine($"\nCountry: {root[0].GetProperty("country")}");
                        Console.WriteLine($"Nombre: {root[0].GetProperty("name")}");
                       

                        // Preguntar si guardar
                        Console.WriteLine("Deseas guardar la universidad en la lista? (s/n)");
                        string respuesta = Console.ReadLine()!;
                        if (respuesta.ToLower() == "s")
                        {
                            var characterObj = new Character
                            {
                                Country = root[0].GetProperty("country").GetString()!,
                                Name = root[0].GetProperty("name").GetString()!,
                                
                            };

                            savedCharacters.Add(characterObj);
                            Console.WriteLine("Universidad guardada en la lista.");
                        }
                        else
                        {
                            Console.WriteLine("No se guardó la universidad");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Universidad no encontrada");
                    }
                    break;

                case 2:
                    if (savedCharacters.Count == 0)
                    {
                        Console.WriteLine("No hay Universidades guardadas.");
                    }
                    else
                    {
                        Console.WriteLine("\n=== Mis universidades ===");
                        foreach (var c in savedCharacters)
                        {
                            Console.WriteLine($"1. {c.Country} ({c.Name}");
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
    public string Country { get; set; } = "";
    public string Name { get; set; } = "";
    
}
