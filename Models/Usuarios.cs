namespace KnowlEdge.Models
{
    public class Usuarios
    {
        private int IdUsuario{get;set;}
        private string NombreUsuario{get;set;}
        private string? Apodo{get;set;}
        private string Mail{get;set;}
        private string Contraseña{get;set;}
        private DateTime FechaRegistro{get;set;}
        private string? Foto{get;set;}

        public Usuarios()
        {
            
        }
        public Usuarios(int idusuario, string nombreusuario, string apodo, string mail, string contraseña, DateTime fecharegistro, string foto)
        {
            IdUsuario = idusuario;
            NombreUsuario = nombreusuario;
            Apodo = apodo;
            Mail = mail;
            Contraseña = contraseña;
            FechaRegistro=fecharegistro;
            Foto = foto;
        }
        public static void CrearCuenta(string nombreUsuario, string mail, string contraseña)
        {
            //Falta comprobar repetición de nombre de usuario y que coincidan las contraseñas
            int idUsuario;
            Usuarios usuario;

            idUsuario = BD.CrearUsuario(nombreUsuario, mail, contraseña, DateTime.Today);
            usuario = new Usuarios(idUsuario, nombreUsuario, null, mail, contraseña, DateTime.Today, null);
            Sesion.IniciarSesion(usuario);
        }
        public static bool AccederCuenta(string mail, string contraseña)
        {
            //Falta comprobar que el mail esté registrado y que la contraseña sea correcta
            bool exito;
            Usuarios usuario;

            usuario = BD.TraerUsuario(mail);
            exito = usuario != null && contraseña == usuario.Contraseña;
            if (exito) Sesion.IniciarSesion(usuario);
            return exito;
        }
    }
}