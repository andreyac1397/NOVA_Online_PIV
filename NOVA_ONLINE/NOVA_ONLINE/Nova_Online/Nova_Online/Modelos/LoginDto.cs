// Nova_Online/Modelos/LoginDto.cs
namespace Nova_Online.Modelos
{
    public sealed class LoginDto
    {
        public sealed class LoginRequest
        {
            public string Usuario { get; set; }
            public string Contrasena { get; set; }
            /// <summary>1 = Empleado, 2 = Cliente</summary>
            public int Tipo { get; set; }
        }

        public sealed class LoginResponse
        {
            public bool Resultado { get; set; }
            public string Id { get; set; }       // identificación validada
            public string Mensaje { get; set; }  // "Exitoso" | error
        }
    }
}


