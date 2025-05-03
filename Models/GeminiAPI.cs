using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


public static class GeminiAPI
{
    private static readonly string apiKey = "AIzaSyBMbf3Q0mObG9gQCbAhbqq7-2U8Unffdk4";


    public static async Task<string> GenerarTexto(List<dynamic> info, string noticia)
    {
        //Generación del prompt
        string prompt = "Te voy a mandar enlaces de noticias. Vos me tenés que decir, para cada uno, si el contenido dice EXACTAMENTE lo mismo que lo que se estaba buscando, asegurándote de que no se contradigan entre sí. Tené en cuenta los hechos de los que se hablan, en lugar de si hablan de un mismo ente y el orden de las cosas en la oración. Decime un porcentaje de veracidad, basado en la coincidencia entre la noticia y la búsqueda. Tené en cuenta las fechas y años mencionados en la búsqueda (si hay) al momento de elaborar las respuestas. No uses asteriscos ni modificadores de texto. Devolvé exclusivamente un JSON que contenga un array de objetos, en donde cada objeto contiene un link al logo de la fuente (que te los voy a mandar después), una breve descripción (no más de 210 caracteres) de si coincide la noticia con la búsqueda y el porcentaje de veracidad. Cada objeto debe tener el mismo formato que este ejemplo: { 'imagenFuente': 'https://www.ejemplo.com/logo' 'descripcion': 'La Nación argumentó contra la mayoría de los sucesos mencionados, pero no todos.', 'veracidad': 20 }. Asegurate de NO poner el código dentro de un bloque de código (o sea, no pongas ```json ```). La búsqueda es: " + noticia + ". Los links, junto a sus respectivos logos, son: ";
        foreach (dynamic item in info) prompt += "link: " + item.link + ", logo: " + item.logo + ", ";

        //API
        using (var client = new HttpClient())
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={apiKey}";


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
                    temperature = 0.0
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
    public static async Task<dynamic[]> GenerarJson(List<dynamic> links, string noticia)
    {
        JArray array = JArray.Parse(await GenerarTexto(links, noticia));
        dynamic[] items = array.Select(jv => (dynamic)jv).ToArray();
        return items;
    }
}




