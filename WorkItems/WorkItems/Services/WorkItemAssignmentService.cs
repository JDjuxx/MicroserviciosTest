using WorkItems.DTO;
using WorkItems.Models;
using WorkItems.Repository;

namespace WorkItems.Services
{
    public class WorkItemAssignmentService
    {
        private readonly WorkItemRepository _repository;
        private readonly UserDTO _userDto;

        public WorkItemAssignmentService(WorkItemRepository repository, UserDTO userDto)
        {
            _repository = repository;
            _userDto = userDto;
        }

        public async Task<WorkItem> CreateAssignWorkItem(WorkItemRequest request)
        {
            //SIEMPRE QUE SE CREA UN NUEVO ITEM DE TRABAJO ESTE SERÁ ASIGNADO A ALGUN USUARIO SI O SI AL FINALIZAR SE RETORNA EL ITEM DE TRABAJO YA ASIGNADO.
            var users = await _userDto.GetUsersAsync();

            var newWorkItem = new WorkItem(request.Title, request.Description, request.Relevance, request.DueDate);

            var workloads = CalculateWorkloads(users);

            var selectedUser = SelectUserForAssignment(newWorkItem, workloads);

            newWorkItem.AssignedUser = selectedUser.Username;
            _repository.AddWorkItem(newWorkItem);
            return newWorkItem;
        }


        public List<UserWorkload> CalculateWorkloads(List<UserData> users)
        {
            //PARA LA ASIGNACION PRIMERO SE CALCULA LA CARGA DE TRABAJO DE CADA USUARIO DIVIDA POR PENDIENTES, PENDIENTES RELEVANTES Y COMPLETADOS
            var items = _repository.GetWorkItems();

            var workloads = users.Select(user => new UserWorkload
            {
                Username = user.Username,

                PendingCount = items.Count(x =>
                    x.AssignedUser == user.Username &&
                    x.Status == "Pending"),

                CompletedCount = items.Count(x =>
                    x.AssignedUser == user.Username &&
                    x.Status == "Completed"),

                HighRelevancePendingCount = items.Count(x =>
                    x.AssignedUser == user.Username &&
                    x.Status == "Pending" &&
                    x.Relevance == "High")
            }).ToList();

            return workloads;
        }

        private UserWorkload SelectUserForAssignment(
            WorkItem item,
            List<UserWorkload> workloads)
        {
            //EN ESTE METODO RECIBIMOS LAS CARGAS DE TRABAJO E IMPLEMENTAMOS LOGICA DE LISTAS PARA OBTENER AL USUARIO QUE MENOS TAREAS TIENE O PARA DETECTAR SI UN USUARIO ESTA SATURADO. AQUI SE SELECCIONA AL USUARIO IDONEO PARA LA TAREA SEGUN LOS REQUERMIENTOS
            var daysUntilDue = (item.DueDate.Date - DateTime.Now.Date).TotalDays;

            var availableUsers = workloads.Where(user => user.HighRelevancePendingCount <= 3).ToList();

            //SE AGREGO UN CONDICIONAL POR SI EXISTE LA POSIBILIDAD QUE TODOS LOS USUARIOS ESTAN SATURADOS ESO SOLAMENTE ES PARA PRUEBAS
            if (!availableUsers.Any())
            {
                throw new Exception("No existen usuarios disponibles para asignar el ítem. Todos los usuarios están saturados.");
            }

            if (daysUntilDue < 3)
            {
                return availableUsers
                    .OrderBy(x => x.PendingCount)
                    .ThenBy(x => x.HighRelevancePendingCount)
                    .ThenBy(x => x.Username)
                    .First();
            }


            if (item.Relevance == "High")
            {
                availableUsers = workloads
                    .Where(x => x.HighRelevancePendingCount <= 3)
                    .ToList();

                if (!availableUsers.Any())
                {
                    availableUsers = workloads;
                }

                return availableUsers
                    .OrderBy(x => x.PendingCount)
                    .ThenBy(x => x.HighRelevancePendingCount)
                    .ThenBy(x => x.Username)
                    .First();
            }

            return workloads
                .OrderBy(x => x.PendingCount)
                .ThenBy(x => x.HighRelevancePendingCount)
                .ThenBy(x => x.Username)
                .First();
        }
    }
}
