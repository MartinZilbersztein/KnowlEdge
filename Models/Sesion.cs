namespace KnowlEdge.Models
{
    public static class Sesion
    {
        public static bool InicioSesion = false;
        public static Usuarios UsuarioActual = new Usuarios();

        public static void IniciarSesion(Usuarios usuario)
        {
            UsuarioActual = usuario;
            InicioSesion = true;
        }
        public static void CerrarSesion(Usuarios usuario)
        {
            UsuarioActual = new Usuarios();
            InicioSesion = false;
        }
        public static bool esAdministrador()
        {
            return UsuarioActual.Administrador;
        }
    }
}