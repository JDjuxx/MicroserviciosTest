using UserManagement.Models;

namespace UserManagement.Repository
{
    public class UserRepository
    {
        private readonly List<User> _users;

        //EN ESTA SITUACIÓN EN VES DE REALIZAR UNA CONEXIÓN A BD. CREE DATOS DE PRUEBA QUEMADOS USUARIOS A,B,C.

        public UserRepository()
        {
            _users = new List<User>
            {
                new User("Usuario A"),
                new User("Usuario B"),
                new User("Usuario C"),
            };
        }

        public List<User> GetUsers() { 
            return _users;
        }



    }
}
