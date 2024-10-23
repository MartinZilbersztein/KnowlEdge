using System.Data.SqlClient;
using Dapper;
namespace KnowlEdge
{
    public static class BD
    {
        private static string _connectionString { get; set; } = @"Server=A-PHZ2-CIDI-19;DataBase=PreguntadORT;Trusted_Connection=true;";
        public static int ObtenerCategoria(int numero)
        {
            int lol = 2;
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "select top 1 * from Categorias where IdCategoria = @pnumero";
                lol = db.QueryFirstOrDefault(sql, new {pnumero = numero});
            }
            return lol;
        }
    }
}