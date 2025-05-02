using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


public static class GeminiAPI
{
    private static readonly string apiKey = "AIzaSyBMbf3Q0mObG9gQCbAhbqq7-2U8Unffdk4";


    public static async Task<string> GenerarTexto(List<string> links, string noticia)
    {
        //Generación del prompt
        string prompt = "Te voy a mandar enlaces de noticias. Vos me tenés que decir, para cada uno, si el contenido es lo que se estaba buscando, o son resultados a otra búsqueda. Tené en cuenta los hechos de los que se hablan, en lugar de si hablan de un mismo ente. Decime un porcentaje de veracidad, basado en la coincidencia entre la noticia y la búsqueda. No uses asteriscos ni modificadores de texto. Devolvé exclusivamente un JSON que contenga un array de objetos, en donde cada objeto contiene nombre de la fuente, link a una imagen del logo de la fuente, una breve descripción de si coincide la noticia con la búsqueda y porcentaje de veracidad. Cada objeto debe tener el mismo formato que este ejemplo: { 'fuente': 'La Nación', 'imagen': 'https://www.lanacion.com/logo', 'descripcion': 'La Nación argumentó contra la mayoría de los sucesos mencionados, pero no todos.', 'veracidad': 20 }. Si hay más de un link de una misma fuente, combinalos en un mismo objeto. No pongas el código dentro de un bloque de código. La búsqueda es: " + noticia + ". Los links son ";
        foreach (string link in links) prompt += link + ", ";
        prompt.Remove(prompt.Length - 2);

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
    public static dynamic[] JSONParse(string json)
    {
        JArray array = JArray.Parse(json);
        dynamic[] items = array.Select(jv => (dynamic)jv).ToArray();
        return items;
    }
}




