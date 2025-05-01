namespace KnowlEdge.Models
{
    public class Links
    {
        private int Id{get;set;}
        private string Link{get;set;}
        public Links()
        {

        }
        public Links(int id, string link)
        {
            Id = id;
            Link = link;
        }
        public List<Links> TraerLinksXNoticia(int idNoticia)
        {
            return BD.TraerLinksXNoticia(idNoticia);
        }
    }
}
