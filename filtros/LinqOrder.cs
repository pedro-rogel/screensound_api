using ScreenSound_api.Models;

namespace ScreenSound_api.Filtros;

internal class LinqOrder
{
    public static void FiltrarTodosOsArtista(List<Musica> musicas)
    {
        var todosOsArtisitas = musicas.OrderBy(musica => musica.Artista).Select(item => item.Artista).Distinct().ToList();
        foreach (var item in todosOsArtisitas)
        {
            Console.WriteLine($"- {item}");
        }
    }
}