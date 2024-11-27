namespace KnowlEdge.Models
{
    public class Temas
    {
        public int IdTema { get; private set; }
        public string Nombre {get; private set; }
        public Temas()
        {

        }
        public Temas(int idtema, string nombre)
        {
            IdTema = idtema;
            Nombre = nombre;
        }
        static public List<Temas> ListarTemas()
        {
            return BD.ListarTemas();
        }
    }

}