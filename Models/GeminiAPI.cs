using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Formatters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


public static class GeminiAPI
{
    private static readonly string apiKey = "AIzaSyA3iJfkkALux9-y9A9u63aty4RlPcQu8gA";
    private static readonly string flash = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}";
    private static readonly string flash_lite = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash-lite:generateContent?key={apiKey}";


    public static async Task<string> GenerarTexto(string prompt)
    {
        using (var client = new HttpClient())
        {
            string url = flash_lite;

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
            Console.WriteLine(resultado);
            string texto = resultado.candidates[0].content.parts[0].text;
            Console.WriteLine(texto);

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
        string prompt = $"Considerando la noticia que te voy a enviar junto con sus resultados, creá una búsqueda de Google que esté relacionada a la noticia difundida, sea o no real. La noticia es {noticia}. Es solo una búsqueda, no lo mandes como un array. Puede ser general, no necesariamente se debe vincular de forma estrecha con la búsqueda realizada. Por ejemplo, si la noticia que te envío es una sobre un equipo de fútbol en un contexto en particular, las demás noticias pueden estar relacionadas a otros equipos. La búsqueda debe ser SIMPLE, algo que haría un humano";
        string texto = await GenerarTexto(prompt);
        return texto;
    }
    public static async Task<string> GenerarBusquedaImagenPrincipal(string noticia)
    {
        string prompt = "Te voy a enviar una noticia. Quiero que la simplifiques de tal forma que, al buscar en Google, se pueda obtener una imagen clave para poder mostrar relacionada a la noticia. Es necesario que, si se muestra el título original de la noticia y la imagen conseguida, se pueda ver que combinan bien. Es importante que sea lo suficientemente simple como para poder obtener una imagen con una API para obtener imágenes. Lo que generes no debe ser igual a la noticia, solo lo suficientemente simple -aunque no sea lo mismo ni refiera a lo mismo- para poder obtener una imagen que cuadre con la noticia. Enviá la búsqueda como UN string -sin nada más, solo la búsqueda generada, sin ningún tipo más de texto, por ejemplo, 'Leandro Paredes', sin nada más de texto-, ya que será directamente utilizada para obtener una imagen. La noticia es " + noticia;
        string texto = await GenerarTexto(prompt);
        return texto;
    }
}



