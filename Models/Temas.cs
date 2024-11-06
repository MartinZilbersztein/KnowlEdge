namespace KnowlEdge.Models
{
    public class Temas
    {
        private int IdTema { get; set; }
        private string Nombre { get; set; }
        public Temas()
        {

        }
        public Temas(int idtema, string nombre)
        {
            IdTema = idtema;
            Nombre = nombre;
        }
        static public List<string> ListarTemas()
        {
            return BD.ListarTemas();
        }
    }

}