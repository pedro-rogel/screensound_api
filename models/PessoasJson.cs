using System.Text.Json;

namespace ScreenSound_api.Models;

internal class PessoaJson
{
    List<Pessoa> listadePessoas { get; }

    public PessoaJson()
    {
        listadePessoas = new();
    }
    public void AddPessoa(Pessoa pessoa)
    {
        listadePessoas.Add(pessoa);
    }
    public void GerarArquivoJson(Pessoa pessoas)
    {

        string json = JsonSerializer.Serialize(new
        {
            nome = pessoas.Nome,
            dados = listadePessoas
        });
        string nomeDoArquivo = $"infomacoes-{pessoas.Nome}.json";
        File.WriteAllText(nomeDoArquivo, json);
        Console.WriteLine("Arquivo Json criado com sucesso");
    }
}