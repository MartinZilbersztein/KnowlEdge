namespace KnowlEdge.Models
{
    public class Usuarios
    {
        private int IdUsuario{get;set;}
        private string Usuario{get;set;}
        private string? Apodo{get;set;}
        private string Mail{get;set;}
        private string Contraseña{get;set;}
        private DateTime FechaRegistro{get;set;}
        private string? Foto{get;set;}
        private int? IdPais{get;set;}

        public Usuarios()
        {
            
        }
        public Usuarios(int idusuario, string usuario, string apodo, string mail, string contraseña, DateTime fecharegistro, string foto, int idpais)
        {
            IdUsuario = idusuario;
            Usuario = usuario;
            Apodo = apodo;
            Mail = mail;
            Contraseña = contraseña;
            FechaRegistro=fecharegistro;
            Foto = foto;
            IdPais = idpais;
        }
        public string RegistrarUsuario()
        {
            return "a";
        }
        public string IniciarSesion()
        {
            return "a";
        }
    }
}