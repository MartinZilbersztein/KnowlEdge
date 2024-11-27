namespace KnowlEdge.Models
{
    public class Sugerencias
    {
        private int IdSugerencia {get; set;}
        private int IdUsuario {get; set;}
        private string ContenidoSugerencia {get; set;}
        public Sugerencias(){}
        public Sugerencias(int idsugerencia, int idusuario, string contenidosugerencia)
        {
            IdSugerencia = idsugerencia;
            IdUsuario = idusuario;
            ContenidoSugerencia = contenidosugerencia;
        }

        static public void CrearSugerencia(string tituloSugerencia, string contenidoSugerencia)
        {
            BD.CrearSugerencia(Sesion.UsuarioActual.IdUsuario, tituloSugerencia, contenidoSugerencia);
        }
    }
}