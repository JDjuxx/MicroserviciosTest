using Microsoft.AspNetCore.Mvc;
using UserManagement.Models;
using UserManagement.Repository;

namespace UserManagement.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {

        
        private readonly UserRepository _repository;

        public UserController(UserRepository repository)
        {
            _repository = repository;
        }

        //SOLO SE CREÓ UN ENDPOINT QUE DEVUELVE TODOS LOS USUARIOS. SE PUEDE CREAR OTRO PARA TRAER SOLO USUARIOS ACTIVOS. PERO ES INNECESARIO PARA LOS FINES DEL EXAMEN
        [HttpGet]
        public ActionResult<List<User>> GetAllUsers() 
        {
            return Ok(_repository.GetUsers());
        }

    }
}
