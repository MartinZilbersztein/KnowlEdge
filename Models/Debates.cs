namespace KnowlEdge.Models
{
    public class Debates
    {
        public int IdDebate {get; private set;}
        public string Titulo {get; private set;}
        private int IdCreador {get; set;}
        private DateTime FechaCreacion {get; set;}
        private string Descripcion {get; set;}
        public int IdImagen{get;set;}
        public int IdTema{get;set;}
        public int Likes{get;set;}
        
        public Debates()
        {
            
        }
        public Debates(int iddebate, string titulo, int idcreador, DateTime fechacreacion, string descripcion, int idtema, int likes)
        {
            IdDebate = iddebate;
            Titulo = titulo;
            IdCreador = idcreador;
            FechaCreacion = fechacreacion;
            Descripcion = descripcion;
            IdTema = idtema;
            Likes = likes;
        }
        public static List<Debates> ListarDebates()
        {
            return BD.ListarDebates();
        }
        public static Debates TraerDebate(int idDebate)
        {
            return BD.TraerDebate(idDebate);
        }
        public static void CrearDebate(string nombre, string descripcion, string? foto, int idTema) //Recibe la ID porque en la view se pone un selector y el value es IdTema
        {
            BD.CrearDebate(Sesion.UsuarioActual.IdUsuario, nombre, descripcion, foto, idTema, DateTime.Today);
        }
    }

}