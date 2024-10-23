namespace KnowlEdge.Models
{
    public class Imagenes
    {
        private int IdImagen {get; set;}
        private int? IdDebate {get; set;}
        private int? IdCampaña {get; set;}
        private string Nombre {get; set;}
        private string UrlImagen {get; set;}
        public Imagenes()
        {
            
        }
        public Imagenes(int idimagen, int iddebate, int idcampaña, string nombre, string urlimagen)
        {
            IdImagen = idimagen;
            IdCampaña = idcampaña;
            Nombre = nombre;
            UrlImagen = urlimagen;
        }
    }

}