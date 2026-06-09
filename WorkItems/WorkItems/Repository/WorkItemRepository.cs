using WorkItems.Models;

namespace WorkItems.Repository
{
    public class WorkItemRepository
    {
        private readonly List<WorkItem> _workItems;

        public WorkItemRepository()
        {
            _workItems = new List<WorkItem>();
        }

        public List<WorkItem> GetWorkItems()
        {
            return _workItems;
        }

        public void AddWorkItem(WorkItem item)
        {
            _workItems.Add(item);
        }

        //ESTOS 2 ULTIMOS METODOS SOLO SE AGREGO PARA DAR UNA TAREA COMO COMPLETA

        public WorkItem? GetById(int id)
        {
            return _workItems.FirstOrDefault(x => x.Id == id);
        }

        public void MarkAsCompleted(int id)
        {
            var item = GetById(id);

            if (item != null)
            {
                item.Status = "Completed";
            }
        }
    }
}
