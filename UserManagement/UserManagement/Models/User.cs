namespace UserManagement.Models
{
    public class User
    {
        //ESTA CLASE ES BÁSICA SOLO SE TIENE UN ID QUE INCREMENTA EN 1 CADA NUEVO REGISTRO. NO ES FUNCIONAL PARA OTROS DESARROLLOS SOLO PARA ESTE EXAMEN. LO MEJOR SERÍA GENERAR UNA LLAVE CON GUUID Y QUE LA BD INCREMENTE EL ID O INDEX ID
        private static int _nextId = 1;

        private string _username;
        private Boolean _status;

        public int Id { get; private set; }

        public string Username { get { return _username; } set { _username = value; } }
        public Boolean Status { get { return _status; } set { _status = value; } }

        public User(string username)
        {
            Id = _nextId++;
            _username = username;
            _status = true;
        }

    }
}