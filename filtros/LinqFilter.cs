using ScreenSound_api.Models;

namespace ScreenSound_api.Filtros;

internal class LinqFilter
{
    public static void FiltrarTodosOsGeneros(List<Musica> musicas)
    {
        var todosOsGenerosMusicais = musicas.Select(generos => generos.Genero).Distinct().ToList();
        todosOsGenerosMusicais.ForEach(item => Console.WriteLine($"- {item}"));
    }

    public static void FiltrarArtisitaPorGeneroMusical(List<Musica> musicas, string genero)
    {
        var todosOsGeneros = musicas.Where(musica => musica.Genero!.Contains(genero)).Select(item => item.Artista).Distinct().ToList();
        Console.WriteLine($"Exibindo artista pelo gênero musical {genero}");
        todosOsGeneros.ForEach(item => Console.WriteLine($"- {item}"));
    }

    public static void FiltrarMusicaPorArtisita(List<Musica> musicas, string artista)
    {
        var musicaPorArtista = musicas.Where(musica => musica.Artista!.Equals(artista)).ToList();
        Console.WriteLine(artista);
        musicaPorArtista.ForEach(item => Console.WriteLine($"- {item.Nome}"));
    }

    public static void FiltrarCsharp(List<Musica> musicas)
    {
        var musicasFiltradas = musicas.Where(musica => musica.Tonalidade!.Equals("C#")).Select(nome => nome.Nome).ToList();
        Console.WriteLine("Musicas em C#");
        musicasFiltradas.ForEach(item => Console.WriteLine($"- {item}"));
    }
}