using System.Text.Json;
using Filmes.Modelos;

using (HttpClient client = new HttpClient())
{
    try
    {
        string resposta = await client.GetStringAsync("https://raw.githubusercontent.com/ArthurOcFernandes/Exerc-cios-C-/curso-4-aula-2/Jsons/TopMovies.json");
        System.Console.WriteLine(resposta);
        var filmes = JsonSerializer.Deserialize<List<Filme>>(resposta);
        filmes[0].ExibirDetalhesDoFilme();
    }
    catch (Exception ex)
    {
        System.Console.WriteLine($"Ocorreu um erro: {ex.Message}");        
    }
}