namespace KnowlEdge.Models
{
    public class UsuariosXNoticias
    {
        public int IdUsuario{get;private set;}
        public string NombreUsuario{get;private set;}
        public int CantidadDeBusquedas{get;private set;}

        public UsuariosXNoticias()
        {
            
        }
        public UsuariosXNoticias(int idUsuario, string nombreUsuario, int busquedas)
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            CantidadDeBusquedas = busquedas;
        }
        public static List<UsuariosXNoticias> TraerUsuariosMasBusquedas(){
            return BD.TraerUsuariosMasBusquedas();
        }
    }
}