namespace DapperLibrary.Models
{
    public class SelectDefinition
    {

        public SelectDefinition(string sqlSelect)
        {
            SqlSelect = sqlSelect;
        }

        public string SqlSelect { get; set; }
    }
}