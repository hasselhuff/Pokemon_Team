using System;
using System.IO;
using System.Text.Json;
using System.Globalization;

class Program
{
    static async Task Main()
    {
        // Variables
        var currentDirectory = Directory.GetCurrentDirectory();
        string saveFileName = "savedTeam.json";
        var saveFilePath = Path.Combine(currentDirectory, saveFileName);
        string[] teamArray = new string[6];
        List<Pokemon> pokemonTeam = new List<Pokemon>();
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;

        for(int i = 0; i < 6; i++)
        {
            Console.Write($"Enter the name of a Pokemon for spot {i}: ");
            string pokemonName = Console.ReadLine();  
            teamArray[i] = pokemonName;
        }

        using (HttpClient client = new HttpClient())
        {
            try
            {
                foreach(string monster in teamArray)
                {
                    string url = $"https://pokeapi.co/api/v2/pokemon/{monster.ToLower()}";
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Pokemon pokemon = JsonSerializer.Deserialize<Pokemon>(responseBody);
                    pokemonTeam.Add(pokemon);
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request error: {e.Message}");
            }

            Console.WriteLine("\nYour team:");
            Console.WriteLine("------------------");
            foreach(var pokemonMember in pokemonTeam)
            {
                Console.WriteLine($"- Name: {textInfo.ToTitleCase(pokemonMember.name)}, ID: {pokemonMember.id}");
            }
            File.WriteAllText(saveFilePath, JsonSerializer.Serialize(pokemonTeam, new JsonSerializerOptions{
                WriteIndented = true
            }));
            Console.WriteLine($"Saved team data to: {saveFilePath}");
        }
    } 
} 
public class Pokemon
{
    public required string name {get; set;}
    public int id {get; set;}
}