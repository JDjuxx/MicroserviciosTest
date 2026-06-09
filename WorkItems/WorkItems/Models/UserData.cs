namespace WorkItems.Models
{
    public class UserData
    {
        //ESTA ES LA DATA QUE VAMOS A RECIBIR DEL OTRO MICROSERVICIO USERMANAGEMENT SOLO PARA OBTENER LOS NOMBRES DE USUARIO YA QUE EL ID NO SE USARÁ
        public int Id { get; set; }
        public string Username { get; set; }
    }
}
