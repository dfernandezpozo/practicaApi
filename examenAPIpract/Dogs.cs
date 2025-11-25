using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

class Dog
{
    public string Raza { get; set; } = "";
    public string Imagen { get; set; } = "";
}

class DogProgram
{
    static HttpClient client = new HttpClient();
    static List<Dog> savedDogs = new List<Dog>();

    static async Task<JsonDocument?> GetDogBreedAsync(string breed)
    {
        try
        {
            var response = await client.GetAsync($"https://dog.ceo/api/breed/{breed.ToLower()}/images/random");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            return JsonDocument.Parse(content);
        }
        catch
        {
            return null;
        }
    }

    public static async Task Main(string[] args)
    {
        int opcion = 0;
        while (opcion != 3)
        {
            Console.WriteLine("\n=== Menú de perros ===");
            Console.WriteLine("1. Buscar perro por raza");
            Console.WriteLine("2. Listar perros guardados");
            Console.WriteLine("3. Salir");
            Console.WriteLine("Ingrese una opción:");

            string opcionInput = Console.ReadLine()!;
            if (!int.TryParse(opcionInput, out opcion))
            {
                Console.WriteLine("Opción no válida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Dime el nombre de la raza:");
                    string breed = Console.ReadLine()!;

                    var dogJson = await GetDogBreedAsync(breed);
                    if (dogJson != null)
                    {
                        var root = dogJson.RootElement;
                        string imageUrl = root.GetProperty("message").GetString()!;
                        string status = root.GetProperty("status").GetString()!;

                        if (status != "success")
                        {
                            Console.WriteLine("No se encontró la raza.");
                            break;
                        }

                        Console.WriteLine($"\nRaza: {breed}");
                        Console.WriteLine($"Imagen: {imageUrl}");
                        Console.WriteLine("¿Deseas guardar este perro? (s/n)");
                        string respuesta = Console.ReadLine()!.ToLower();

                        if (respuesta == "s")
                        {
                            savedDogs.Add(new Dog { Raza = breed, Imagen = imageUrl });
                            Console.WriteLine("Perro guardado.");
                        }
                        else
                        {
                            Console.WriteLine("No se guardó el perro.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Error al obtener datos del perro.");
                    }
                    break;

                case 2:
                    if (savedDogs.Count == 0)
                    {
                        Console.WriteLine("No hay perros guardados.");
                    }
                    else
                    {
                        Console.WriteLine("\n=== Perros guardados ===");
                        int i = 1;
                        foreach (var d in savedDogs)
                        {
                            Console.WriteLine($"{i}. {d.Raza} → {d.Imagen}");
                            i++;
                        }
                    }
                    break;

                case 3:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
    }
}
