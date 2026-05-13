using System.Text.Json.Serialization;

namespace Paise.Modelos
{
    internal class Pais
    {
        [JsonPropertyName("nome")]
        public string? Nome { get; set; }

        [JsonPropertyName("capital")]
        public string? Capital { get; set; }

        [JsonPropertyName("populacao")]
        public int? Populacao { get; set; }

        [JsonPropertyName("continente")]
        public string? Continente { get; set; }

        [JsonPropertyName("idioma")]
        public string? Idioma{ get; set; }

        public void ExibirDetalhesDoPais()
        {
        System.Console.WriteLine($"Pais: {Nome}");
        System.Console.WriteLine($"Capital: {Capital}");
        System.Console.WriteLine($"População: {Populacao}");
        System.Console.WriteLine($"Continente: {Continente}");
        System.Console.WriteLine($"Idioma: {Idioma}");
        }
    }
}