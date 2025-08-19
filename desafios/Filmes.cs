using System.Text.Json;
using System.Text.Json.Serialization;
using Filmes.Models;


namespace Filmes.Models
{
    class Filme
    {
        [JsonPropertyName("title")]
        public string? Titulo { get; set; }

        [JsonPropertyName("fullTitle")]
        public string? TituloCompleto { get; set; }

        [JsonPropertyName("year")]
        public string? AnoLancamento { get; set; }

        [JsonPropertyName("crew")]
        public string? Equipe { get; set; }
        public string FichaTecnica => $"Titulo: {Titulo} ({AnoLancamento}) - Titulo Completo: {TituloCompleto} Equipe: [{Equipe}]";
    }

}

class Main
{

    static async Task Run()
    {
        using HttpClient client = new();
        {
            try
            {
                var resp = await client.GetStringAsync("https://raw.githubusercontent.com/ArthurOcFernandes/Exerc-cios-C-/curso-4-aula-2/Jsons/TopMovies.json");
                var filmes = JsonSerializer.Deserialize<List<Filme>>(resp);
                filmes?.ForEach(item => Console.WriteLine(item.FichaTecnica));
                Console.WriteLine(resp);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Temos um problema: {e}");
                throw new Exception(e.Message, e);
            }
        }
        await Run();
    }

}

