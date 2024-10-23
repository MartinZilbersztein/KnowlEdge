namespace KnowlEdge.Models
{
    public class Periodistas
    {
        private int IdPeriodista{get;set;}
        private string Nombre{get;set;}
        private string Logo{get;set;}
        public Periodistas()
        {

        }
        public Periodistas(int idperiodista, string nombre, string logo)
        {
            IdPeriodista = idperiodista;
            Nombre = nombre;
            Logo = logo;
        }
    }
}
