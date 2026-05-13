using System.Text.Json.Serialization;

namespace Filmes.Modelos
{
    internal class Filme
    {
        [JsonPropertyName("Filme")]
        public string? Title{ get; set; }

        [JsonPropertyName("Ano")]
        public string? Year{ get; set; }

        [JsonPropertyName("Elenco")]
        public string? Crew{ get; set; }

        [JsonPropertyName("Ranking")]
        public string? Rank{ get; set; }

        [JsonPropertyName("Avaliação")]
        public string? ImDbRating{ get; set; }

        public void ExibirDetalhesDoFilme()
        {
            System.Console.WriteLine($"Filme: {Title}");
            System.Console.WriteLine($"Ano: {Year}");
            System.Console.WriteLine($"Elenco: {Crew}");
            System.Console.WriteLine($"Ranking: {Rank}");
            System.Console.WriteLine($"Avaliação: {ImDbRating}");
        }
    }
}