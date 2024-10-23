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
                fuentes = db.Query<Fuentes>(sql, new {Tema = pTema}).ToList();
            }
            return fuentes;
        }
    }
}