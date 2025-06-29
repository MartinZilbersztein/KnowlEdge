using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Formatters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


public static class GeminiAPI
{
    private static readonly string apiKey = "AIzaSyBMbf3Q0mObG9gQCbAhbqq7-2U8Unffdk4";


    public static async Task<string> GenerarTexto(string prompt)
    {
        using (var client = new HttpClient())
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                   new
                   {
                       parts = new[]
                       {
                           new { text = prompt }
                       }
                   }
               },
                generationConfig = new
                {
                    temperature = 0.0,
                    response_mime_type = "application/json"
                }
            };

            var json = JsonConvert.SerializeObject(requestBody);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            dynamic resultado = JsonConvert.DeserializeObject(responseJson);
            string texto = resultado.candidates[0].content.parts[0].text;

            return texto;
        }
    }


    public static async Task<dynamic[]> GenerarJson(string prompt, List<dynamic> info, string noticia)
    {
        foreach (dynamic item in info) prompt += "link: " + item.link + ", logo: " + item.logo + ", ";

        JArray array = JArray.Parse(await GenerarTexto(prompt));
        dynamic[] items = array.Select(jv => (dynamic)jv).ToArray();
        return items;
    }
    public static async Task<string> GenerarImagen(string noticia)
    {
        string prompt = $"Esta es la búsqueda de la noticia:{noticia} . Devolveme un link de una imagen correspondiente al caso";
        string link = await GenerarTexto(prompt);
        return link;
    }

    public static async Task<string> GenerarBusqueda(dynamic[] resultados, string noticia)
    {
        string prompt = $"Considerando la noticia que te voy a enviar junto con sus resultados, creá una búsqueda de Google que esté relacionada a la noticia difundida, sea o no real. La noticia es {noticia}. Es solo una búsqueda, no lo mandes como un array. Puede ser general, no necesariamente se debe vincular de forma estrecha con la búsqueda realizada. La búsqueda debe ser SIMPLE, algo que haría un humano";
        string texto = await GenerarTexto(prompt);
        return texto;
    }
}



