using Microsoft.AspNetCore.Mvc;
using WorkItems.DTO;
using WorkItems.Models;
using WorkItems.Repository;
using WorkItems.Services;

namespace WorkItems.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkItemsController : ControllerBase
    {
        private readonly WorkItemAssignmentService _assignmentService;
        private readonly WorkItemRepository _repository;
        private readonly UserDTO _userData;

        //LAS VARIABLES Y FUNCIONES SE ENCUENTRAN EN INGLES SIN EMBARGO SE DECIDIO QUE LOS MENSAJES DE RESPUESTA SEAN EN ESPAÑOL

        public WorkItemsController(
            WorkItemAssignmentService assignmentService,
            WorkItemRepository repository,
            UserDTO userClient)
        {
            _assignmentService = assignmentService;
            _repository = repository;
            _userData = userClient;
        }

        [HttpGet]
        public ActionResult<List<WorkItem>> GetAllWorkItems()
        {
            return Ok(_repository.GetWorkItems());
        }

        //PARA EL POST SE USO EL SIGUIENTE PAYLOAD EN JSON PARA LAS PRUEBAS
        /*{
          "title": "Tarea urgente",
          "description": "Resolver caso crítico",
          "dueDate": "2026-06-11T00:00:00",
          "relevance": "High"
        }*/
        [HttpPost]
        public async Task<ActionResult<WorkItem>> CreateWorkItem(WorkItemRequest request)
        {
            try
            {
                var item = await _assignmentService.CreateAssignWorkItem(request);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //SE CREÓ ESTE ENDPOINT DE FORMA EXTRA PARA PROBAR EN LOS USUARIOS QUE TENIAN UNA TAREA Y LA COMPLETARON SE LE QUITA DE PENDIENTES LA TAREA
        [HttpPut("{id}/complete")]
        public ActionResult CompleteWorkItem(int id)
        {
            var item = _repository.GetById(id);

            if (item == null)
            {
                return NotFound("No se encontró el ítem de trabajo.");
            }

            _repository.MarkAsCompleted(id);

            return Ok("Ítem marcado como completado.");
        }


        //SE CREÓ ESTE ENDPOINT PARA VER LA CARGA DE TRABAJO POR USUARIOS
        [HttpGet("workload")]
        public async Task<ActionResult<List<UserWorkload>>> GetWorkload()
        {
            var users = await _userData.GetUsersAsync();
            var workload = _assignmentService.CalculateWorkloads(users);
            return Ok(workload);
        }
    }
}
