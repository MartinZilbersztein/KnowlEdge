namespace KnowlEdge.Models
{
    public class Paises
    {
        private int IdPais { get; set; }
        private string Nombre { get; set; }
        public Paises()
        {

        }
        public Paises(int idpais, string nombre)
        {
            IdPais = idpais;
            Nombre = nombre;
        }

    }

}