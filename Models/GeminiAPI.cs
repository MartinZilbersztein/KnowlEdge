using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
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


    public static async Task<dynamic[]> GenerarJson(List<dynamic> info, string noticia)
    {
        string prompt = "Te voy a mandar enlaces de noticias. Vos me tenés que decir, para cada uno, si el contenido da el mismo veredicto que lo que se estaba buscando, asegurándote de que no se contradigan entre sí. Tené en cuenta los hechos de los que se hablan, en lugar de si hablan de un mismo ente y el orden de las cosas en la oración. Si se mencionan fechas y años en la búsqueda, también tomalas en cuenta al momento de elaborar las respuestas, de lo contrario ignorá las fechas. Decime un porcentaje de veracidad, basado en los parámetros que te dije antes. Si en la búsqueda hay detalles que no se especifican en las noticias, pero la premisa principal coincide, ponele 90% de veracidad. Si la premisa principal coincide, pero hay algún detalle de la búsqueda que sea contradecido por las noticias, ponele 50% de veracidad. Si la premisa principal coincide pero las noticias tienen más detalles que la búsqueda, ponele 100% de veracidad. Si la premisa principal NO coincide, incluso aunque hayan detalles que sí, ponele 0% de veracidad. No uses asteriscos ni modificadores de texto. Devolvé exclusivamente un JSON que contenga un array de objetos, en donde cada objeto contiene el nombre de la fuente, un link al logo de la fuente (que te los voy a mandar después), una breve descripción (no más de 200 caracteres) del contenido de la noticia, mencionando el nombre de la fuente y hablando sobre la búsqueda también, pero sin mencionar si coinciden o no (eso ponelo en el porcentaje de veracidad) y el porcentaje de veracidad. Cada objeto debe tener este formato: { 'fuente': string, 'imagenFuente': string, 'descripcion': string, 'veracidad': int }. La búsqueda es: " + noticia + ". Los links, junto a sus respectivos logos, son: ";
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
}




