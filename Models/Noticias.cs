namespace KnowlEdge.Models
{
    public class Noticias
    {
        private int IdNoticia{get;set;}
        private string Nombre{get;set;}
        private int IdTema{get;set;}
        private bool Frecuente{get;set;}
        private string Link{get;set;}
        private string Descripcion{get;set;}
        private string Imagen{get;set;}
        public Noticias()
        {

        }
        public Noticias(int idnoticia, string nombre, int idtema, bool frecuente, string link)
        {
            IdNoticia = idnoticia;
            Nombre = nombre;
            IdTema = idtema;
            Frecuente = frecuente;
            Link = link;
        }
        public static List<Noticias> ListarNoticiasFrecuentes()
        {
            return BD.ListarNoticiasFrecuentes();
        }
    }
}

