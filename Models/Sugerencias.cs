namespace KnowlEdge.Models
{
    public class Sugerencias
    {
        private int IdSugerencia {get; set;}
        private int IdUsuario {get; set;}
        private string ContenidoSugerencia {get; set;}
        public Sugerencias()
        {

        }
        public Sugerencias(int idsugerencia, int idusuario, string contenidosugerencia)
        {
            IdSugerencia = idsugerencia;
            IdUsuario = idusuario;
            ContenidoSugerencia = contenidosugerencia;
        }

    }

}