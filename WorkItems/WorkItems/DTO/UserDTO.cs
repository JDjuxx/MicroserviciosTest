using System.Text.Json;
using WorkItems.Models;

namespace WorkItems.DTO
{
    public class UserDTO
    {
        //ESTA ES LA CONEXION CON EL OTRO MICROSERVICIO PARA OBTENER LA LISTA DE USUARIOS.
        private readonly HttpClient _httpClient;

        public UserDTO(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<UserData>> GetUsersAsync()
        {
            
            var response = await _httpClient.GetAsync("api/User");
            response.EnsureSuccessStatusCode();

            var responseData = await response.Content.ReadAsStringAsync();
            var users = JsonSerializer.Deserialize<List<UserData>>(
                responseData,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return users ?? new List<UserData>();
        }
    }
}
