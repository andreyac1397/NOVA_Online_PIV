namespace Nova_Online.Modelos
{
    public class UsuarioDTO
    {
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string Correo { get; set; }
        public string Usuario { get; set; }
        public string Contrasena { get; set; }   // si el WS no la devuelve, déjala vacía
        public string Estado { get; set; }       // "Activo" | "Inactivo"
        public int Tipo { get; set; }         // 1 Empleado | 2 Cliente
    }

    public class RespuestaWS
    {
        public bool Resultado { get; set; }
        public string Mensaje { get; set; }
    }
}
