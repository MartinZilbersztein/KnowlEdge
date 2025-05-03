using Microsoft.AspNetCore.Mvc;
using KnowlEdge.Models;
using System;
using System.Collections;
using SerpApi;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Reflection;
namespace KnowlEdge.Models
{
    public static class SerpAPI
    {
        public static JObject Test()
        {
            JObject data = JObject.Parse(File.ReadAllText("Resultados2SerpAPI.json"));
            return data;
        }
    }
}