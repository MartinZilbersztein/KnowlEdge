using System.Data.SqlClient;
using Dapper;
namespace KnowlEdge.Models
{
    public static class BD
    {
        private static string _connectionString { get; set; } = @"Server=A-PHZ2-CIDI-19;DataBase=PreguntadORT;Trusted_Connection=true;";
        public static List<Fuentes> ObtenerFuentes(string Tema)
        {
            List<Fuentes> fuentes = new List<Fuentes>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "exec TraerFuente @pTema";
                fuentes = db.Query<Fuentes>(sql, new {pTema = Tema}).ToList();
            }
            return fuentes;
        }
    }
}