using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


public static class GeminiAPI
{
   private static readonly string apiKey = "";


   public static async Task<string> GenerarTexto(string prompt)
   {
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
                generationConfig = new {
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
}




