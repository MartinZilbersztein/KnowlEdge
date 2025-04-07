using DuckDuckGo.Net;

public static class DuckDuckGoSearch
{
    public static void Buscar(string busqueda)
    {
        var search = new Search();

        var jsonString = search.TextQuery(busqueda, "C:/Program Files (x86)/Google/Chrome/Application/chrome.exe", ResponseFormat.Json);

        Console.WriteLine(jsonString);
    }
}