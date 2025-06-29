using System.Net.Http;
using System.Threading.Tasks;

public static class LectorHTML
{
    public static async Task<string> LeerHtml(string url)
    {
        using var httpClient = new HttpClient();
        var response = await httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}