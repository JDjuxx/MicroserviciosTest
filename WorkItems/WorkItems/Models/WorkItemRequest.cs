namespace WorkItems.Models
{
    //ES EL OBJETO JSON QUE SE OBTENDRÁ DEL POST Y LO MAPEAMOS A ESTE OBJETO
    public class WorkItemRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Relevance { get; set; }
    }
}
