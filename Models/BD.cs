using System.Data.SqlClient;
using Dapper;
namespace KnowlEdge.Models
{
    public static class BD
    {
        private static string _connectionString { get; set; } = @"Server=A-PHZ2-CIDI-19;DataBase='Knowl Edge';Trusted_Connection=true;";
        public static List<Fuentes> ObtenerFuentes(string pTema = null)
        {
            List<Fuentes> fuentes = new List<Fuentes>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerFuente";//El parámetro pTema se utiliza directamente en la Base de Datos
                fuentes = db.Query<Fuentes>(sql, new { Tema = pTema }).ToList();
            }
            return fuentes;
        }
        public static int CrearUsuario(string usuario, string mail, string contraseña, DateTime fechaRegistro)
        {
            int idUsuario;
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_CrearUsuario";
                idUsuario = db.QueryFirstOrDefault(sql, new { NombreUsuario = usuario, Mail = mail, Contraseña = contraseña, FechaCreacion = fechaRegistro });
            }
            return idUsuario;
        }
        public static List<Usuarios> ListarUsuarios()
        {
            List<Usuarios> Usuarios = new List<Usuarios>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_ListarUsuarios";//El parámetro pTema se utiliza directamente en la Base de Datos
                Usuarios = db.QueryFirstOrDefault(sql).ToList();
            }
            return Usuarios;
        }
    }
}