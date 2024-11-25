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
        public int? IdImagen{get;private set;}
        static public bool sesionIniciada {get;private set;}= false;

        public Usuarios()
        {
            
        }
        public Usuarios(int idusuario, string nombreusuario, string apodo, string mail, string contraseña, DateTime fecharegistro, int idImagen)
        {
            IdUsuario = idusuario;
            NombreUsuario = nombreusuario;
            Apodo = apodo;
            Mail = mail;
            Contraseña = contraseña;
            FechaRegistro=fecharegistro;
            IdImagen = idImagen;
        }
        public static void CrearCuenta(string nombreUsuario, string mail, string contraseña)
        {
            //Falta comprobar repetición de nombre de usuario y que coincidan las contraseñas
            int idUsuario;
            Usuarios usuario;

            idUsuario = BD.CrearUsuario(nombreUsuario, mail, contraseña, DateTime.Today);
            usuario = new Usuarios(idUsuario, nombreUsuario, null, mail, contraseña, DateTime.Today, 1);
            Sesion.IniciarSesion(usuario);
        }
        public static bool AccederCuenta(string mail, string contraseña)
        {
            bool exito;
            Usuarios usuario;

            usuario = BD.TraerUsuario(mail);
            exito = usuario != null && contraseña == usuario.Contraseña;
            if (exito) 
            {
                Sesion.IniciarSesion(usuario); 
                sesionIniciada = true;
            }
            return exito;
        }
        public static string TraerImagen()
        {
            return BD.TraerImagenXUsuario(Sesion.UsuarioActual.IdUsuario);
        }
    }
}