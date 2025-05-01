using System.Data.SqlClient;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.TagHelpers;
namespace KnowlEdge.Models
{
    public static class BD
    {
        private static string _connectionString { get; set; } = @"Server=localhost\SQLEXPRESS;Database=Knowl Edge;Trusted_Connection=true";
        //FUENTES
        public static List<Fuentes> ObtenerFuentes(string? pTema = null)
        {
            List<Fuentes> fuentes = new List<Fuentes>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerFuente";
                fuentes = db.Query<Fuentes>(sql, new { Tema = pTema }).ToList();
            }
            return fuentes;
        }
        //NOTICIAS
        public static List<Noticias> ListarNoticiasFrecuentes()
        {
            List<Noticias> noticias = new List<Noticias>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerNoticiasFrecuentes";
                noticias = db.Query<Noticias>(sql).ToList();
            }
            return noticias;
        }
        public static double TraerPorcentajeFalsas()
        {
            double porcentaje;
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerNoticiasFalsas";
                porcentaje = db.QueryFirstOrDefault<double>(sql);
            }
            return porcentaje;
        }

        public static List<Links> TraerLinksXNoticia(int idNoticia)
        {
            List<Links> links;
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerLinksXNoticia";
                links = db.Query<Links>(sql, new {IdNoticia = idNoticia}).ToList();
            }
            return links;
        }
        //USUARIO
        public static int CrearUsuario(string usuario, string mail, string contraseña, DateTime fechaRegistro)
        {
            int idUsuario;
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_CrearUsuario";
                idUsuario = db.QueryFirstOrDefault<int>(sql, new { NombreUsuario = usuario, Mail = mail, Contraseña = contraseña, FechaCreacion = fechaRegistro });
            }
            return idUsuario;
        }
        public static List<Usuarios> ListarUsuarios()
        {
            List<Usuarios> Usuarios = new List<Usuarios>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_ListarUsuarios";
                Usuarios = db.Query<Usuarios>(sql).ToList();
            }
            return Usuarios;
        }
        public static Usuarios TraerUsuario(string mail)
        {
            Usuarios Usuario = new Usuarios();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerUsuario";
                Usuario = db.QueryFirstOrDefault<Usuarios>(sql, new { @Mail = mail });
            }
            return Usuario;
        }
        public static Usuarios TraerUsuarioXId(int idUsuario)
        {
            Usuarios Usuario = new Usuarios();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerUsuarioXId";
                Usuario = db.QueryFirstOrDefault<Usuarios>(sql, new { IdUsuario = @idUsuario });
            }
            return Usuario;
        }
        public static string TraerImagenXUsuario(int pidUsuario)
        {
            string linkImagen;
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerImagenXUsuario";
                linkImagen = db.QuerySingleOrDefault<string>(sql, new { @IdUsuario = pidUsuario });
            }
            return linkImagen;
        }

        public static int CambiarDatos(int idusuario, string usuario, string apodo, string mail)
        {
            int sePudoCambiar;
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_CambiarDatos";
                sePudoCambiar = db.QueryFirstOrDefault<int>(sql, new { IdUsuario = @idusuario, NombreUsuario = @usuario, Apodo = @apodo, Mail = @mail });
            }
            return sePudoCambiar;
        }
        public static void CambiarContraseña(int idUsuario, string contraseña)
        {
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_CambiarContraseña";
                db.Execute(sql, new { @IdUsuario = idUsuario, @Contraseña = contraseña });
            }
        }

        public static void EliminarCuenta(int pidUsuario)
        {
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_EliminarCuenta";
                db.Execute(sql, new { @IdUsuario = pidUsuario });
            }
        }

        public static List<UsuariosXNoticias> TraerUsuariosMasBusquedas()
        {
            List<UsuariosXNoticias> usuarios = new List<UsuariosXNoticias>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerUsuariosMasBusquedas";
                usuarios = db.Query<UsuariosXNoticias>(sql).ToList();
            }
            return usuarios;
        }

        public static void AnadirBusqueda(int idUsuario)
        {
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_AnadirBusqueda";
                db.Execute(sql, new {IdUsuario = idUsuario});
            }
        }



        //DEBATES
        public static void CrearDebate(int idUsuario, string nombre, string descripcion, string? foto, int idTema, DateTime fechaCreacion)
        {
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_CrearDebate";
                db.Execute(sql, new { IdCreador = idUsuario, Nombre = nombre, Descripcion = descripcion, Foto = foto, IdTema = idTema, FechaCreacion = fechaCreacion });
            }
        }
        public static List<Debates> ListarDebates()
        {
            List<Debates> Debates = new List<Debates>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_ListarDebates";
                Debates = db.Query<Debates>(sql).ToList();
            }
            return Debates;
        }
        public static Debates TraerDebate(int piddebate)
        {
            Debates Debate = new Debates();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerDebate";
                Debate = db.QueryFirstOrDefault<Debates>(sql, new { idDebate = @piddebate });
            }
            return Debate;
        }
        public static List<Imagenes> ListarImagenes(int? pidDebate = null)
        {
            List<Imagenes> Imagenes = new List<Imagenes>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerImagenXDebates";
                Imagenes = db.Query<Imagenes>(sql, new { idDebate = @pidDebate }).ToList();
            }
            return Imagenes;
        }
        public static Imagenes TraerImagenXDebate(int? idDebate)
        {
            Imagenes imagen = new Imagenes();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerImagenXDebates";
                imagen = db.QueryFirstOrDefault<Imagenes>(sql, new { IdDebate = @idDebate });
            }
            return imagen;
        }
        public static List<Temas> ListarTemas()
        {
            List<Temas> Temas = new List<Temas>();
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_TraerTemas";
                Temas = db.Query<Temas>(sql).ToList();
            }
            return Temas;
        }

        //COMENTARIOS
        public static void InsertarComentario(int idDebate, int idUsuario, string contenido, int? idPrevio, int nivelNesteado)
        {
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_InsertarComentarioDebate";
                db.Execute(sql, new { IdDebate = idDebate, IdUsuario = idUsuario, Contenido = contenido, IdPrevio = idPrevio, NivelNesteado = nivelNesteado });
            }
        }

        //SUGERENCIAS
        public static void CrearSugerencia(int idUsuario, string tituloSugerencia, string contenidoSugerencia)
        {
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_InsertarSugerencia";
                db.Execute(sql, new { IdUsuario = idUsuario, tituloSugerencia = tituloSugerencia, ContenidoSugerencia = contenidoSugerencia });
            }
        }

        //REPORTAR
        public static void CrearReporte(int idUsuario, string tituloReporte, string contenidoReporte)
        {
            using (SqlConnection db = new SqlConnection(_connectionString))
            {
                string sql = "SP_InsertarReporte";
                db.Execute(sql, new { IdUsuario = @idUsuario, TituloReporte = @tituloReporte, ContenidoReporte = @contenidoReporte });
            }
        }
    }
}