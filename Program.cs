using System.Text.Json;
using ScreenSound_api.Models;
using ScreenSound_api.Filtros;

// static void ExibirTodosGeneros(List<Musica> musicas)
// {
//     musicas.ForEach(item => Console.WriteLine(item.Genero));
// }

// static void ExibirMusicasFiltradasPorNome(List<Musica> musicas)
// {
//     foreach (var item in musicas.OrderBy(nome => nome.Nome))
//     {
//         Console.WriteLine(item.Nome);
//     }
// }

// static void FiltrarArtisitaPorGenero(List<Musica> musicas, string genero)
// {
//     foreach (var item in musicas)
//     {
//         if (item.Genero == genero)
//         {
//             Console.WriteLine($"{item.Artista} / {item.Genero}");
//         }
//     }
//     //pop, Dance/Electronic

// }

// static void FiltrarMusicaPorArtista(List<Musica> musicas, string artista)
// {
//     foreach (var item in musicas)
//     {
//         if (item.Artista == artista)
//         {
//             Console.WriteLine($"{item.Artista} | {item.Nome}");
//         }

//     }
// }

// static void TodosArtisitas(List<Musica> musicas)
// {
//     foreach (var item in musicas.OrderBy(nomeArtista => nomeArtista.Artista))
//     {
//         Console.WriteLine(item.Artista);
//     }
// }

// Acima está as filtragens em um unico arquivo

using (HttpClient client = new())
{
    try
    {
        var resp = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        var musicas = JsonSerializer.Deserialize<List<Musica>>(resp)!;
        // musicas[1].ExibirDetalhesDaMusica();
        // LinqFilter.FiltrarTodosOsGeneros(musicas);
        // LinqOrder.FiltrarTodosOsArtista(musicas);
        // LinqFilter.FiltrarArtisitaPorGeneroMusical(musicas, "rock");
        // LinqFilter.FiltrarMusicaPorArtisita(musicas, "Post Malone");
        LinqFilter.FiltrarCsharp(musicas);

        // var musicasFavoritas = new MusicasPreferidas("Pedro Rogel");
        // musicasFavoritas.AdicionarMusicasFavoritas(musicas[1]);
        // musicasFavoritas.AdicionarMusicasFavoritas(musicas[377]);
        // musicasFavoritas.AdicionarMusicasFavoritas(musicas[4]);
        // musicasFavoritas.AdicionarMusicasFavoritas(musicas[6]);
        // musicasFavoritas.AdicionarMusicasFavoritas(musicas[1467]);
        // musicasFavoritas.exibirMusicasFavoritas();
        // musicasFavoritas.GerarArquivoJson();

    }
    catch (Exception ex)
    {
        Console.WriteLine($"Temos um problema: {ex}");
        throw new Exception(ex.Message, ex);
    }
}


