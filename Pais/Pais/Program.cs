using System.Text.Json;
using Paise.Modelos;


using (HttpClient client = new HttpClient())
{
    try
    {
        string resposta = await client.GetStringAsync("https://raw.githubusercontent.com/ArthurOcFernandes/Exerc-cios-C-/curso-4-aula-2/Jsons/Paises.json");
        Console.WriteLine(resposta);
        var paises = JsonSerializer.Deserialize<List<Pais>>(resposta); 
        paises [0].ExibirDetalhesDoPais();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ocorreu um erro: {ex.Message}");
    }
    
}