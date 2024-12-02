namespace KnowlEdge.Models
{
    public class Usuarios
    {
        public int IdUsuario{get;private set;}
        public string NombreUsuario{get;private set;}
        public string? Apodo{get;private set;}
        public string Mail{get;private set;}
        public string Contraseña{get;private set;}
        public DateTime FechaRegistro{get;private set;}
        public int IdImagen{get;private set;}
        public string? URLImagen{get; private set;}

        public Usuarios()
        {
            
        }
        public Usuarios(int idusuario, string nombreusuario, string? apodo, string mail, string contraseña, DateTime fecharegistro, int idImagen, string? urlImagen)
        {
            IdUsuario = idusuario;
            NombreUsuario = nombreusuario;
            Apodo = apodo;
            Mail = mail;
            Contraseña = contraseña;
            FechaRegistro=fecharegistro;
            IdImagen = idImagen;
            URLImagen = urlImagen;
        }
        public static void CrearCuenta(string nombreUsuario, string mail, string contraseña)
        {
            //Falta comprobar repetición de nombre de usuario y que coincidan las contraseñas
            int idUsuario;
            Usuarios usuario;

            idUsuario = BD.CrearUsuario(nombreUsuario, mail, contraseña, DateTime.Today);
            usuario = new Usuarios(idUsuario, nombreUsuario, null, mail, contraseña, DateTime.Today, 1, "/images/imagenDefault.png");
            Sesion.IniciarSesion(usuario);
        }
        public static bool AccederCuenta(string mail, string contraseña)
        {
            bool exito;
            Usuarios usuario;

            usuario = BD.TraerUsuario(mail);
            if (usuario != null) usuario.URLImagen = TraerImagen(Sesion.UsuarioActual.IdUsuario);
            exito = usuario != null && contraseña == usuario.Contraseña;
            if (exito) Sesion.IniciarSesion(usuario);
            return exito;
        }
        public static string TraerImagen(int idUsuario)
        {
            return BD.TraerImagenXUsuario(idUsuario);
        }
        public static void EliminarCuenta()
        {
            BD.EliminarCuenta(Sesion.UsuarioActual.IdUsuario);
        }
        public static void CerrarSesion()
        {
            Sesion.CerrarSesion(Sesion.UsuarioActual);
        }
        
        public static int CambiarDatos(string? usuario, string? nombre, string? apodo, string? mail)
        {
            int sePudoCambiar = BD.CambiarDatos(Sesion.UsuarioActual.IdUsuario, usuario, apodo, mail);
            return sePudoCambiar;
        }
        public static bool CambiarContraseña(string contraseña, string confirmacionContraseña)
        {
            bool sePudoCambiar = false;
            if (contraseña == confirmacionContraseña)
            {
                BD.CambiarContraseña(contraseña);
                sePudoCambiar = true;
            }
            return sePudoCambiar;
        }   
    }
}