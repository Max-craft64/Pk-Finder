using System.Text.Json;
using System.Collections.Generic;

namespace PokeFinder.Service
{
    internal class PokeApiService
    {
        private HttpClient client = new HttpClient();

        public async Task<List<string?>> Get()
        {
            var PokeRecup = await client.GetAsync("https://pokeapi.co/api/v2/pokemon");
            var JSON = await PokeRecup.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(JSON);
            var results = doc.RootElement.GetProperty("results");

            List<string?> names = new List<string?>();

            foreach (var NomUnique in results.EnumerateArray())
            {
                string? name = NomUnique.GetProperty("name").GetString();
                names.Add(name);

                Console.WriteLine($"Nom du Pokemon : {name}");
            }
            return names;
        }

        public async Task<string> GetId(string id)
        {
            var PokeRecup = await client.GetAsync($"https://pokeapi.co/api/v2/pokemon/{id}");
            var JSON = await PokeRecup.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(JSON);
            string? name = doc.RootElement.GetProperty("name").GetString();

            Console.WriteLine("");
            return $"Le nom du Pokemon avec l'ID {id} est : {name}";
        }

        public async Task<string> GetFrId(string id)
        {
            var response = await client.GetAsync($"https://pokeapi.co/api/v2/pokemon-species/{id}");
            var json = await response.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(json);
            var namesArray = doc.RootElement.GetProperty("names");

            foreach (var entry in namesArray.EnumerateArray())
            {
                var lang = entry.GetProperty("language").GetProperty("name").GetString();

                if (lang == "fr")
                {
                    return entry.GetProperty("name").GetString();
                }
            }
            return null;
        }
    }
}
