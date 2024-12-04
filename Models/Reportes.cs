namespace KnowlEdge.Models
{
    public class Reportes
    {
        private int IdReporte {get; set;}
        private int IdUsuario {get; set;}
        private string ContenidoReporte {get; set;}
        public Reportes(){}
        public Reportes(int idreporte, int idusuario, string contenidoreporte)
        {
            IdReporte = idreporte;
            IdUsuario = idusuario;
            ContenidoReporte = contenidoreporte;
        }

        static public void CrearReporte(string tituloReporte, string contenidoReporte)
        {
            BD.CrearReporte(Sesion.UsuarioActual.IdUsuario, tituloReporte, contenidoReporte);
        }
    }
}