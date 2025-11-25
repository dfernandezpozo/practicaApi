// using System;
// using System.Net.Http;
// using System.Text.Json;
// using System.Threading.Tasks;
// using System.Collections.Generic;

// class PokemonProgram
// {
//     static HttpClient client = new HttpClient();
//     static List<Character> savedCharacters = new List<Character>();

//     static async Task<JsonDocument?> GetPokemonListAsync()
//     {
//         try
//         {
//             var response = await client.GetAsync("https://pokeapi.co/api/v2/pokemon/");
//             if (!response.IsSuccessStatusCode) return null;

//             var content = await response.Content.ReadAsStringAsync();
//             return JsonDocument.Parse(content);
//         }
//         catch
//         {
//             return null;
//         }
//     }

//     static async Task Main(string[] args)
//     {
//         int opcion = 0;
//         while (opcion != 3)
//         {
//             Console.WriteLine("\n=== Menú de personajes ===");
//             Console.WriteLine("1. Buscar pokemon por nombre (lista)");
//             Console.WriteLine("2. Listar pokemon guardados");
//             Console.WriteLine("3. Salir");

//             Console.Write("Ingrese una opción: ");
//             if (!int.TryParse(Console.ReadLine(), out opcion))
//             {
//                 Console.WriteLine("Opción inválida.");
//                 continue;
//             }

//             switch (opcion)
//             {
//                 case 1:
//                     Console.Write("Dime el nombre del pokemon: ");
//                     string name = Console.ReadLine()!.ToLower();

//                     var json = await GetPokemonListAsync();

//                     if (json == null)
//                     {
//                         Console.WriteLine("Error obteniendo lista de Pokémon.");
//                         break;
//                     }

//                     var results = json.RootElement.GetProperty("results");

//                     bool found = false;
//                     JsonElement foundPokemon = new JsonElement();

//                     foreach (var p in results.EnumerateArray())
//                     {
//                         if (p.GetProperty("name").GetString()!.ToLower() == name)
//                         {
//                             found = true;
//                             foundPokemon = p;
//                             break;
//                         }
//                     }

//                     if (!found)
//                     {
//                         Console.WriteLine("Pokémon no encontrado en la página 1.");
//                         break;
//                     }

//                     Console.WriteLine($"\nNombre: {foundPokemon.GetProperty("name")}");
//                     Console.WriteLine($"URL: {foundPokemon.GetProperty("url")}");

//                     Console.Write("\n¿Guardar? (s/n): ");
//                     if (Console.ReadLine()!.ToLower() == "s")
//                     {
//                         savedCharacters.Add(new Character
//                         {
//                             Name = foundPokemon.GetProperty("name").GetString()!,
//                             URL = foundPokemon.GetProperty("url").GetString()!
//                         });
//                         Console.WriteLine("Guardado.");
//                     }

//                     break;

//                 case 2:
//                     if (savedCharacters.Count == 0)
//                     {
//                         Console.WriteLine("No hay Pokémon guardados.");
//                     }
//                     else
//                     {
//                         Console.WriteLine("\n=== Pokémon Guardados ===");
//                         int i = 1;
//                         foreach (var c in savedCharacters)
//                         {
//                             Console.WriteLine($"{i}. {c.Name} → {c.URL}");
//                             i++;
//                         }
//                     }
//                     break;

//                 case 3:
//                     Console.WriteLine("Saliendo...");
//                     break;

//                 default:
//                     Console.WriteLine("Opción inválida.");
//                     break;
//             }
//         }
//     }
// }

// class Character
// {
//     public string Name { get; set; } = "";
//     public string URL { get; set; } = "";
// }
