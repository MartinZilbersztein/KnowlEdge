namespace KnowlEdge.Models
{
    public class Debates
    {
        private int IdDebate {get; set;}
        public string Titulo {get; private set;}
        private int IdCreador {get; set;}
        private DateTime FechaCreacion {get; set;}
        private string Descripcion {get; set;}
        public int IdImagen{get;set;}
        public int IdTema{get;set;}
        
        public Debates()
        {
            
        }
        public Debates(int iddebate, string titulo, int idcreador, DateTime fechacreacion, string descripcion, int idtema)
        {
            IdDebate = iddebate;
            Titulo = titulo;
            IdCreador = idcreador;
            FechaCreacion = fechacreacion;
            Descripcion = descripcion;
            IdTema = idtema;
        }
        public static List<Debates> ListarDebates()
        {
            return BD.ListarDebates();
        }

    }

}