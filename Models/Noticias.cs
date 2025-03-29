namespace KnowlEdge.Models
{
    public class Noticias
    {
        public int IdNoticia{get;set;}
        public string Nombre{get;set;}
        private int IdTema{get;set;}
        private bool Frecuente{get;set;}
        private string Link{get;set;}
        public string Descripcion{get;set;}
        private string Imagen{get;set;}
        public string Veracidad{get;set;}
        public Noticias()
        {

        }
        public Noticias(int idnoticia, string nombre, int idtema, bool frecuente, string link, string descripcion, string veracidad)
        {
            IdNoticia = idnoticia;
            Nombre = nombre;
            IdTema = idtema;
            Frecuente = frecuente;
            Link = link;
            Descripcion = descripcion;
            Veracidad = veracidad;
        }
        public static List<Noticias> ListarNoticiasFrecuentes()
        {
            return BD.ListarNoticiasFrecuentes();
        }
        public static double TraerPorcentajeFalsas(){
            return BD.TraerPorcentajeFalsas();
        }
        
    }
}

