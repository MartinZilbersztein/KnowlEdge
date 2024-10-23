namespace KnowlEdge.Models
{
    public class FechasBusqueda
    {
        private int IdFecha { get; set; }
        private int IdNoticia { get; set; }
        private DateTime FechaBusqueda { get; set; }
        public FechasBusqueda()
        {
            
        }
        public FechasBusqueda(int idfecha, int idnoticia, DateTime fechabusqueda)
        {
            IdFecha = idfecha;
            IdNoticia = idnoticia;
            FechaBusqueda = fechabusqueda;
        }
    }
}
