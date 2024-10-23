namespace KnowlEdge.Models
{
    public class Debates
    {
        private int IdDebate {get; set;}
        private string Titulo {get; set;}
        private int IdCreador {get; set;}
        private DateTime FechaCreacion {get; set;}
        private string Descripcion {get; set;}
        
        public Debates()
        {
            
        }
        public Debates(int iddebate, string titulo, int idcreador, DateTime fechacreacion, string descripcion)
        {
            IdDebate = iddebate;
            Titulo = titulo;
            IdCreador = idcreador;
            FechaCreacion = fechacreacion;
            Descripcion = descripcion;
        }

    }

}