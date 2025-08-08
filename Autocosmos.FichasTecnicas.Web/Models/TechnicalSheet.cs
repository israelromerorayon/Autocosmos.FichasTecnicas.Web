namespace Autocosmos.FichasTecnicas.Web.Models
{
    public class TechnicalSheet
    {
        public Dictionary<string, Dictionary<string, string>> Categorias { get; set; }

        public TechnicalSheet()
        {
            Categorias = new Dictionary<string, Dictionary<string, string>>();
        }
    }
}
