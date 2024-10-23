namespace KnowlEdge.Models
{
    public class Usuarios
    {
        private int IdUsuario{get;set;}
        private string Usuario{get;set;}
        private string Nombre{get;set;}
        private string Apellido{get;set;}
        private string Mail{get;set;}
        private string Contraseña{get;set;}
        private DateTime FechaRegistro{get;set;}
        private string Foto{get;set;}
        private int IdPais{get;set;}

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