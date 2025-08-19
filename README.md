# 🎵 Projeto API de Músicas

Uma API RESTful que fornece informações sobre músicas, consumindo dados de um endpoint externo com detalhes completos sobre diversas faixas musicais.

## 📋 Sobre o Projeto

Esta API serve como uma interface para acessar dados de músicas a partir de uma fonte externa, fornecendo endpoints para listagem, filtragem e busca de informações musicais.

## 🔗 Endpoint de Dados

Os dados são consumidos do seguinte endpoint:
```
https://guilhermeonrails.github.io/api-csharp-songs/songs.json
```

## 🎶 Estrutura dos Dados

Cada música é representada por um objeto JSON com as seguintes propriedades:

| Chave | Tipo | Descrição |
|-------|------|-----------|
| **`id`** | Número | Identificador único da música no sistema |
| **`name`** | String | Nome/título da música |
| **`artist`** | String | Artista ou banda que interpreta a música |
| **`album`** | String | Álbum onde a música foi originalmente lançada |
| **`genre`** | String | Gênero musical (Rock, Pop, MPB, etc.) |
| **`year`** | Número | Ano de lançamento da música |
| **`duration`** | Número | Duração da música em segundos |
| **`youtubeLink`** | String | URL para o vídeo oficial no YouTube (pode ser null) |
| **`spotifyLink`** | String | URL para a música no Spotify (pode ser null) |
| **`imageUrl`** | String | URL para a capa do álbum ou imagem representativa |
| **`isExplicit`** | Booleano | Indica se a música contém conteúdo explícito |

## 📦 Exemplo de Dados

```json
{
  "id": 1,
  "name": "Bohemian Rhapsody",
  "artist": "Queen",
  "album": "A Night at the Opera",
  "genre": "Rock",
  "key":0,
  "year": 1975,
  "duration": 355,
  "youtubeLink": "https://www.youtube.com/watch?v=fJ9rUzIMcZQ",
  "spotifyLink": "https://open.spotify.com/track/4u7EnebtmKWzUH433cf5Qv",
  "imageUrl": "https://example.com/queen-night-at-opera.jpg",
  "isExplicit": false
}
```


## 👨‍💻 Desenvolvido por

[Pedro Rogel] - [pedrorogel3@gmail.com]

---

**Nota:** Esta API consome dados externos fornecidos por `https://guilhermeonrails.github.io/api-csharp-songs/songs.json`. A disponibilidade e precisão dos dados dependem dessa fonte externa.
