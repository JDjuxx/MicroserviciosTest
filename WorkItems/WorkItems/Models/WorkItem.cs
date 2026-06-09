namespace WorkItems.Models
{
    public class WorkItem
    {
        private static int _nexId = 1;
        private string _title;
        private string _description;
        private string _relevance;
        private DateTime _dueDate;
        private string _status;
        private string _assignedUser;

        public int Id { get; private set; }
        public string Title { get { return _title; } set{ _title = value; } }
        public string Description { get { return _description; } set{ _description = value; } }
        public string Relevance { get { return _relevance; } set{ _relevance = value; } }
        public string Status { get { return _status; } set { _status = value; } }
        public DateTime DueDate { get { return _dueDate; } set{ _dueDate = value; } }
        public string AssignedUser { get { return _assignedUser; } set{ _assignedUser = value; } }

        //SE AGREGÓ UNA VARIABLE EXTRA DE STATUS PARA DETERMINAR SI LOS USUARIOS TIENEN TAREAS PENDIENTES O NO AUNQUE EL MODIFICAR EL STATUS ES UN EXTRA DEL EXAMEN NO SE CONTEMPLO EN LOS REQUERIMIENTOS PERO IGUAL SE HIZO.

        public WorkItem(string title, string description, string relevance, DateTime dueDate)
        {
            Id = _nexId++;
            _title = title;
            _description = description;
            _relevance = relevance;
            _status = "Pending";
            _dueDate = dueDate;
            _assignedUser = string.Empty;
        }

    }
}
