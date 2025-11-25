using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

//===================================================
// 1) Clase modelo (CÁMBIALA según la API)
//===================================================
class Item
{
    public string Campo1 { get; set; } = "";
    public string Campo2 { get; set; } = "";
}

//===================================================
// 2) Programa principal
//===================================================
class ApiProgram
{
    static HttpClient client = new HttpClient();

    // Lista donde se guardarán los elementos buscados
    static List<Item> savedItems = new List<Item>();

    //===================================================
    // FUNCIÓN genérica para consultar la API
    // Cambia la URL según necesites
    //===================================================
    static async Task<JsonDocument?> GetFromApiAsync(string parametro)
    {
        try
        {
            string url = $"https://URL-DE-LA-API/{parametro}";
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            string json = await response.Content.ReadAsStringAsync();
            return JsonDocument.Parse(json);
        }
        catch
        {
            return null;
        }
    }

    //===================================================
    // MAIN
    //===================================================
    public static async Task Main(string[] args)
    {
        int opcion = 0;

        while (opcion != 3)
        {
            Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
            Console.WriteLine("1. Buscar datos en la API");
            Console.WriteLine("2. Listar datos guardados");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Ingrese parámetro de búsqueda:");
                    string parametro = Console.ReadLine()!;

                    var json = await GetFromApiAsync(parametro);

                    if (json == null)
                    {
                        Console.WriteLine("Error consultando la API.");
                        break;
                    }

                    try
                    {
                        //===========================================================
                        // Aquí debes adaptar las propiedades al JSON de tu examen
                        // Ejemplo de lectura:
                        // var value1 = json.RootElement.GetProperty("x").GetString();
                        // var value2 = json.RootElement.GetProperty("y").GetString();
                        //===========================================================

                        string campo1 = json.RootElement.GetProperty("CAMPO1_JSON").GetString()!;
                        string campo2 = json.RootElement.GetProperty("CAMPO2_JSON").GetString()!;

                        Console.WriteLine($"\nResultado:");
                        Console.WriteLine($"Campo1: {campo1}");
                        Console.WriteLine($"Campo2: {campo2}");

                        Console.WriteLine("\n¿Guardar este elemento? (s/n)");
                        string guardar = Console.ReadLine()!.ToLower();

                        if (guardar == "s")
                        {
                            savedItems.Add(new Item
                            {
                                Campo1 = campo1,
                                Campo2 = campo2
                            });

                            Console.WriteLine("Elemento guardado.");
                        }
                        else
                        {
                            Console.WriteLine("No se guardó el elemento.");
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Error al leer propiedades del JSON (estructura diferente).");
                    }
                    break;

                case 2:
                    if (savedItems.Count == 0)
                    {
                        Console.WriteLine("No hay elementos guardados.");
                    }
                    else
                    {
                        Console.WriteLine("\n=== ELEMENTOS GUARDADOS ===");
                        int index = 1;

                        foreach (var item in savedItems)
                        {
                            Console.WriteLine($"{index}. {item.Campo1} → {item.Campo2}");
                            index++;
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
