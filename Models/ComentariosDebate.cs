namespace KnowlEdge.Models
{
    public class ComentariosDebate
    {
        private int IdComentario {get; set;}
        private int IdDebate {get; set;}
        private int IdUsuario {get; set;}
        private string Contenido {get; set;}

        public ComentariosDebate()
        {
            
        }       
        public ComentariosDebate(int idcomentario, int iddebate, int idusuario, string contenido)
        {
            IdComentario = idcomentario;
            IdDebate = iddebate;
            IdUsuario = idusuario;
            Contenido = contenido;    
        }
        public void InsertarComentario(int idDebate, string contenido, int? idPrevio, int nivelNesteado)
        {
            BD.InsertarComentario(idDebate, Sesion.UsuarioActual.IdUsuario, contenido, idPrevio, nivelNesteado);
        }
    }

}