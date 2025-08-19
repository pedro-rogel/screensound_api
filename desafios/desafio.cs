// class Desafio
// {
//     static async Task Main()
//     {
//         using HttpClient client = new();
//         try
//         {
//             string repos = await client.GetStringAsync("https://www.cheapshark.com/api/1.0/deals");
//         }
//         catch (Exception ex)
//         {
//             throw new Exception(ex.Message, ex);
//         }
//     }
// }