namespace KnowlEdge.Models
{
    public class Fuentes
    {
        private int IdFuente {get; set;}
        public string Nombre {get; set;}
        public string Logo {get; set;}

        static public List<Fuentes> mostrarFuentes()
        {
            List<Fuentes> Fuentes = new List<Fuentes>();
            Fuentes = BD.ObtenerFuentes(null);
            return Fuentes;
        }
    }

}