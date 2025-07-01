namespace KnowlEdge.Models
{
    public static class VeryfakearNoticia
    {
        public static int[] veracidad = { 97 };
        public static string[] imagenPrincipal = { "https://dims.apnews.com/dims4/default/1462e9f/2147483647/strip/true/crop/4093x2728+0+0/resize/599x399!/quality/90/?url=https%3A%2F%2Fassets.apnews.com%2F09%2F69%2F0c5a4481bd2548c818961b58fb69%2F8d9620c69f9243bd87ea622fea249148" };
        public static string[] noticia = { "Israel ataca a Irán", "Inflación de 8% en junio, en Argentina", "Recesión de la clase media", "Perón ocultó a los Nazis", "Renunció Trump", "Salas no jugará en River", "Fluminense eliminó al Inter", "El PSG le ganó al Inter", "Flamengo venció al Bayern", "Se cancela PSG vs. Bayern", "Paredes vuelve a Boca" };
        public static dynamic[,] resultados = new dynamic[11, 10];
        public static dynamic[,] relacionadas = new dynamic[11, 10];
        public static void hacerResultados(){
            resultados[0,0].veracidad = 90;
            resultados[0,0].imagenFuente = "https://serpapi.com/searches/6863dbbecc56d3d5053243c2/images/f0470795ecfeb3d79d9f67f29ca8d01445a59dab3a463d1a1f82532ad26d3c6f.png";
            resultados[0,0].fuente = "Wikipedia";
            resultados[0,0].descripcion = "El artículo de Wikipedia describe la guerra entre Irán e Israel, detallando el conflicto y sus antecedentes.";

            resultados[0,1].veracidad = 100;
            resultados[0,1].imagenFuente = "https://serpapi.com/searches/6863dbbecc56d3d5053243c2/images/f0470795ecfeb3d79d9f67f29ca8d014c9ac31d2a1488283d9243050ce055c0f.png";
            resultados[0,1].fuente = "Al Jazeera";
            resultados[0,1].descripcion = "La noticia de Al Jazeera habla sobre el conflicto entre Israel e Irán, mencionando ataques aéreos en curso y una guerra de palabras.";

            resultados[0,2].veracidad = 100;
            resultados[0,2].imagenFuente = "https://serpapi.com/searches/6863dbbecc56d3d5053243c2/images/f0470795ecfeb3d79d9f67f29ca8d014e2509533d46e626a01a1457feb637913.png";
            resultados[0,2].fuente = "AP News";
            resultados[0,2].descripcion = "El artículo de AP News trata sobre la guerra entre Israel e Irán, incluyendo discusiones sobre un posible ataque nuclear y conversaciones en Ginebra.";

            resultados[0,3].veracidad = 100;
            resultados[0,3].imagenFuente = "https://serpapi.com/searches/6863dbbecc56d3d5053243c2/images/f0470795ecfeb3d79d9f67f29ca8d014635f64feeb7999238a89288dd714ffdc.png";
            resultados[0,3].fuente = "AS";
            resultados[0,3].descripcion = "La noticia de AS habla sobre la respuesta de Irán a EE.UU. y un alto el fuego anunciado por Trump entre Israel e Irán en el contexto del conflicto en Oriente Medio.";
        }
        public static void hacerRelacionadas(){
            relacionadas[0,0].Nombre = "Tensiones Geopolíticas en Medio Oriente";
            relacionadas[0,0].Imagen = "https://serpapi.com/searches/6863df1f2c2bb402b0234011/images/7f4820613cb80b58da6f36186632aa9bbe9f914071c4cc36add314fea07b0e3a.png";
            relacionadas[0,0].Link = "https://www.e-consulta.com/tags/tensiones%20geopol%C3%ADticas%20Medio%20Oriente";

            relacionadas[0,1].Nombre = "Trump regresa al G7";
            relacionadas[0,1].Imagen = "https://serpapi.com/searches/6863df1f2c2bb402b0234011/images/7f4820613cb80b58da6f36186632aa9b5698ce733b31e1ecb839882d2a99d663.png";
            relacionadas[0,1].Link = "https://urgente24.com/trump-regresa-al-g7-tensiones-geopoliticas-y-una-agenda-economica-marcada-la-incertidumbre-n603628";

            relacionadas[0,2].Nombre = "Desplome en las bolsas de oriente";
            relacionadas[0,2].Imagen = "https://serpapi.com/searches/6863df1f2c2bb402b0234011/images/7f4820613cb80b58da6f36186632aa9bc161dc02be671a28099905cbb861bcba.png";
            relacionadas[0,2].Link = "https://www.e-consulta.com/nota/2024-08-05/economia/lunes-negro-se-desploman-las-bolsas-de-oriente-temen-crisis-mundial";

            relacionadas[0,3].Nombre = "Análisis de materias primas";
            relacionadas[0,3].Imagen = "https://serpapi.com/searches/6863df1f2c2bb402b0234011/images/7f4820613cb80b58da6f36186632aa9b37b8bbfcef49c37080dff0cb6f601f4f.png";
            relacionadas[0,3].Link = "https://www.xtb.com/lat/analisis-y-noticias/analisis-de-mercado/resumen-de-materias-primas-petroleo-gas-natural-cacao-y-oro-02-07-2024";
        }
    }
}
