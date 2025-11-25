// using System;
// using System.Net.Http;
// using System.Text.Json;
// using System.Threading.Tasks;
// using System.Collections.Generic;

// class Program
// {
//     static HttpClient client = new HttpClient();
//     static List<Character> savedCharacters = new List<Character>();

//     static async Task<JsonDocument?> GetCharacterAsync(string name)
//     {
//         try
//         {
//             var response = await client.GetAsync($"https://rickandmortyapi.com/api/character/?name={name.ToLower()}");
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
//             Console.WriteLine("1. Buscar personaje por nombre");
//             Console.WriteLine("2. Listar personajes guardados");
//             Console.WriteLine("3. Salir");

//             Console.WriteLine("Ingrese una opción:");
//             string opcionInput = Console.ReadLine()!;
//             if (!int.TryParse(opcionInput, out opcion))
//             {
//                 Console.WriteLine("Opción no válida. Por favor ingrese un número.");
//                 continue;
//             }

//             switch (opcion)
//             {
//                 case 1:
//                     Console.WriteLine("Dime el nombre del personaje que deseas buscar:");
//                     string name = Console.ReadLine()!;

//                     var character = await GetCharacterAsync(name);

//                     if (character != null)
//                     {
//                         var root = character.RootElement;
//                         var first = root.GetProperty("results")[0];

//                         Console.WriteLine($"\nNombre: {first.GetProperty("name")}");
//                         Console.WriteLine($"Estado: {first.GetProperty("status")}");
//                         Console.WriteLine($"Especie: {first.GetProperty("species")}");
//                         Console.WriteLine($"Género: {first.GetProperty("gender")}");

//                         // Preguntar si guardar
//                         Console.WriteLine("Deseas guardar el personaje en la lista? (s/n)");
//                         string respuesta = Console.ReadLine()!;
//                         if (respuesta.ToLower() == "s")
//                         {
//                             var characterObj = new Character
//                             {
//                                 Name = first.GetProperty("name").GetString()!,
//                                 Status = first.GetProperty("status").GetString()!,
//                                 Species = first.GetProperty("species").GetString()!,
//                                 Gender = first.GetProperty("gender").GetString()!
//                             };

//                             savedCharacters.Add(characterObj);
//                             Console.WriteLine("Personaje guardado en la lista.");
//                         }
//                         else
//                         {
//                             Console.WriteLine("No se guardó el personaje.");
//                         }
//                     }
//                     else
//                     {
//                         Console.WriteLine("Personaje no encontrado");
//                     }
//                     break;

//                 case 2:
//                     if (savedCharacters.Count == 0)
//                     {
//                         Console.WriteLine("No hay personajes guardados.");
//                     }
//                     else
//                     {
//                         Console.WriteLine("\n=== Mis personajes ===");
//                         foreach (var c in savedCharacters)
//                         {
//                             Console.WriteLine($"1. {c.Name} ({c.Species} - {c.Status})");
//                         }
//                     }
//                     break;

//                 case 3:
//                     Console.WriteLine("Saliendo...");
//                     break;

//                 default:
//                     Console.WriteLine("Opción no válida.");
//                     break;
//             }
//         }
//     }
// }

// class Character
// {
//     public string Name { get; set; } = "";
//     public string Status { get; set; } = "";
//     public string Species { get; set; } = "";
//     public string Gender { get; set; } = "";
// }
