namespace KnowlEdge.Models
{
    public class UsuariosXNoticias
    {
        public int IdUsuario{get;private set;}
        public string NombreUsuario{get;private set;}
        public int Busquedas{get;private set;}

        public UsuariosXNoticias()
        {
            
        }
        public UsuariosXNoticias(int idUsuario, string nombreUsuario, int busquedas)
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            Busquedas = busquedas;
        }
    }
}