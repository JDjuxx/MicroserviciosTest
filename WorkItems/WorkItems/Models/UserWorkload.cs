namespace WorkItems.Models
{
    public class UserWorkload
    {
        //SE ESTABLECIO UN OBJETO DE CARGA DE TRABAJO PARA ANALIZAR LA CARGA PARA CADA USUARIO Y ASIGNAR TAREAS DEPENDIENDO DE ELLO.
        public string Username { get; set; }
        public int PendingCount { get; set; }
        public int CompletedCount { get; set; }
        public int HighRelevancePendingCount { get; set; }
    }
}
