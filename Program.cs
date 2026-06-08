using System;
using System.IO;
using System.Text.Json;
using System.Globalization;

public class Pokemon
{
    public string? name { get; set; }
    public int id { get; set; }
    public List<PokemonType>? types { get; set; }
}

public class PokemonType
{
    public int slot { get; set; }
    public TypeInfo? type { get; set; }
}

public class TypeInfo
{
    public string? name { get; set; }
}
public enum PokemonTypeEnum
{
    normal,
    fire,
    water,
    electric,
    grass,
    ice,
    fighting,
    poison,
    ground,
    flying,
    psychic,
    bug,
    rock,
    ghost,
    dragon,
    dark,
    steel,
    fairy
}

class Program
{

    static async Task Main()
    {
        DateTime startTime = DateTime.Now;
        // Variables
        var currentDirectory = Directory.GetCurrentDirectory();
        string saveFileName = "savedTeam.json";
        List<Pokemon> pokemonTeam = new List<Pokemon>();
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
    

        for(int i = 0; i < 3; i++)
        {
            Console.Write($"Enter the name of a Pokemon for spot {i}: ");
            string? pokemonName = Console.ReadLine();  
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = $"https://pokeapi.co/api/v2/pokemon/{pokemonName.ToLower()}";
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Pokemon? pokemon = JsonSerializer.Deserialize<Pokemon>(responseBody);
                    PokemonTypeEnum pokemonType;
                    if (Enum.TryParse(pokemon.types?[0].type?.name, true, out pokemonType))
                    pokemonTeam.Add(pokemon);
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Request error: {e.Message}");
                }
            }
        }
                Console.WriteLine("------------------------------------");
                Console.WriteLine("|              Your Team           |");
                Console.WriteLine("------------------------------------");
                foreach(var pokemonMember in pokemonTeam)
                {
                    string typeName = "Unknown";
                    PokemonTypeEnum pokemonType;
                    if (
                        pokemonMember.types != null && 
                        pokemonMember.types.Count > 0 &&
                        Enum.TryParse(pokemonMember.types[0].type?.name, true, out pokemonType))
                        {
                            typeName = pokemonType.ToString();
                        }
                    Console.WriteLine($"   * Name: {textInfo.ToTitleCase(pokemonMember.name)}, ID: {pokemonMember.id}, Type: {typeName}");
                }
                var saveFilePath = Path.Combine(currentDirectory, saveFileName);
                File.WriteAllText(saveFilePath, JsonSerializer.Serialize(pokemonTeam, new JsonSerializerOptions { WriteIndented = true }));
                Console.WriteLine($"\nSaved team data to: {saveFilePath}");
                DateTime stopTime = DateTime.Now;
                TimeSpan difference = stopTime - startTime;
                Console.WriteLine($"Program ran for {difference.TotalSeconds} seconds.");
    }
} 