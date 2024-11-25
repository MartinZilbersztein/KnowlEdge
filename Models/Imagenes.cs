namespace KnowlEdge.Models
{
    public class Imagenes
    {
        private int IdImagen {get; set;}
        public string UrlImagen {get; private set;}
        public Imagenes()
        {
            
        }
        public Imagenes(int idimagen, int iddebate, int idcampaña, string nombre, string urlimagen)
        {
            IdImagen = idimagen;
            UrlImagen = urlimagen;
        }
        static public List<Imagenes> ListarImagenes()
        {
            return BD.ListarImagenes();
        }
        static public Imagenes TraerImagen (int idDebate)
        {
            return BD.TraerImagenXDebate(idDebate);
        }
    }

}