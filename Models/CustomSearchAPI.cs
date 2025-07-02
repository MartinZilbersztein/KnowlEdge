using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KnowlEdge.Models
{
    public static class CustomSearchAPI
    {
        private const string apiUrl = "https://www.googleapis.com/customsearch/v1";
        private const string cx = "238e56bf2e6cd4cc6";
        private static string[] apiKeys = { "AIzaSyA4_RRbDkmOqkBvhXKl1LFUdXLmoIyfKbM", "" };
        private static string apiKey = apiKeys[0];
        public static async Task<string> BuscarImagen(string query)
        {
            try
            {
                using var httpClient = new HttpClient();
                var requestUri = $"{apiUrl}?cx={cx}&key={apiKey}&q={query}&searchType=image&imgType=photo";

                var response = await httpClient.GetAsync(requestUri);
                response.EnsureSuccessStatusCode();
                string jsonResponse = await response.Content.ReadAsStringAsync();
                JObject content = JObject.Parse(jsonResponse);

                if (content["items"] == null)
                    return null;

                JArray results1 = (JArray)content["items"];

                foreach (var resultado in results1)
                {
                    string displayLink = resultado["displayLink"]?.ToString();
                    int height = int.TryParse(resultado["image"]?["height"]?.ToString(), out int h) ? h : 0;
                    int width = int.TryParse(resultado["image"]?["width"]?.ToString(), out int w) ? w : 0;

                    if (!(displayLink.Contains("wikipedia") ||
                        displayLink.Contains("instagram.com") ||
                        displayLink.Contains("x.com") ||
                        displayLink.Contains("twitter.com") ||
                        displayLink.Contains("facebook.com") ||
                        displayLink.Contains("tiktok.com") ||
                        displayLink.Contains("youtube.com") ||
                        height > width))
                    {
                        return resultado["link"]?.ToString();
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR BuscarImagen] {ex.GetType().Name}: {ex.Message}");
                return null;
            }


            /*using (var httpClient = new HttpClient())
            {
                var requestUri = $"{apiUrl}?cx={cx}&key={apiKey}&q={query}&searchType=image&imgType=photo";
                var response = await httpClient.GetAsync(requestUri);
                response.EnsureSuccessStatusCode();

                JObject content = JObject.Parse(await response.Content.ReadAsStringAsync());
                JArray results1 = (JArray)content["items"];
                Console.WriteLine(results1);
                dynamic[] results2 = results1.Select(jv => (dynamic)jv).ToArray();
                string imagen = "";
                foreach (dynamic resultado in results2)
                {
                    if (!(resultado.displayLink.ToString().Substring(3, 9) == "wikipedia" ||
                    resultado.displayLink.ToString() == "www.instagram.com" ||
                    resultado.displayLink.ToString() == "www.x.com" ||
                    resultado.displayLink.ToString() == "www.twitter.com" ||
                    resultado.displayLink.ToString() == "www.facebook.com" ||
                    resultado.displayLink.ToString() == "www.tiktok.com" ||
                    resultado.displayLink.ToString() == "www.youtube.com" || resultado.image.height > resultado.image.width)) imagen = resultado.link.ToString();
                }*/
            /*string displayLink;
            var resultado = results2[0];
            do
            {
                Console.WriteLine(contador);
                displayLink = results2[contador].displayLink.ToString();
                resultado = results2[contador];
                contador++;
            } while ((displayLink.Substring(3, 9) == "wikipedia" ||
            displayLink == "www.instagram.com" ||
            displayLink == "www.x.com" ||
            displayLink == "www.twitter.com" ||
            displayLink == "www.facebook.com" ||
            displayLink == "www.tiktok.com" ||
            displayLink == "www.youtube.com" || resultado.image.height > resultado.image.width) && contador < results2.Length);
            string imagen = results2[contador].link;*/
            /*int contador = 0;
            JArray jarray1 = (JArray)content["items"];
            dynamic[] array1 = jarray1.Select(jv => (dynamic)jv).ToArray();
            string displayLink = array1[contador].displayLink.ToString();
            while ((displayLink.Substring(3, 9) == "wikipedia" ||
            displayLink == "www.instagram.com" ||
            displayLink == "www.x.com" ||
            displayLink == "www.twitter.com" ||
            displayLink == "www.facebook.com" ||
            displayLink == "www.tiktok.com" ||
            displayLink == "www.youtube.com") && contador < array1.Length)
            {
                contador++;
                displayLink = array1[contador].displayLink.ToString();
            }
            JArray jarray2 = (JArray)array1[contador].pagemap["cse_image"];
            dynamic[] array2 = jarray2.Select(jv => (dynamic)jv).ToArray();
            string imagen = array2[0].src.ToString();*/
        }
    }
}