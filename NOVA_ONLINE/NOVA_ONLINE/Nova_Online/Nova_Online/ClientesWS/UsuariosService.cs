using Nova_Online.Modelos;

namespace Nova_Online.ClientesWS
{
    // Contrato mínimo que consume tu UI
    public interface IUsuariosService
    {
        UsuarioDTO ObtenerPorIdentificacion(string identificacion);
        RespuestaWS ModificarUsuario(UsuarioDTO dto);
        RespuestaWS CambiarEstado(string identificacion, string nuevoEstado);
    }

    public sealed class UsuariosService : IUsuariosService
    {
#if HAS_REFUSUARIOS
        // ← Esta parte solo se compila cuando agreguen la referencia y activen el símbolo
        private readonly RefUsuarios.UsuariosServiceClient _client =
            new RefUsuarios.UsuariosServiceClient();

        public UsuarioDTO ObtenerPorIdentificacion(string identificacion)
        {
            var r = _client.ObtenerPorIdentificacion(identificacion);
            if (r == null) return null;
            return new UsuarioDTO
            {
                Identificacion = r.Identificacion,
                Nombre         = r.Nombre,
                PrimerApellido = r.PrimerApellido,
                SegundoApellido= r.SegundoApellido,
                Correo         = r.Correo,
                Usuario        = r.Usuario,
                Contrasena     = r.Contrasena,
                Estado         = r.Estado,
                Tipo           = r.Tipo
            };
        }

        public RespuestaWS ModificarUsuario(UsuarioDTO dto)
        {
            var req = new RefUsuarios.ModificarUsuarioRequest
            {
                Identificacion = dto.Identificacion,
                Nombre         = dto.Nombre,
                PrimerApellido = dto.PrimerApellido,
                SegundoApellido= dto.SegundoApellido,
                Correo         = dto.Correo,
                Usuario        = dto.Usuario,
                Contrasena     = dto.Contrasena,
                Estado         = dto.Estado,
                Tipo           = dto.Tipo
            };
            var resp = _client.ModificarUsuario(req);
            return new RespuestaWS { Resultado = resp.Resultado, Mensaje = resp.Mensaje };
        }

        public RespuestaWS CambiarEstado(string identificacion, string nuevoEstado)
        {
            var req = new RefUsuarios.CambiarEstadoUsuarioRequest
            {
                Identificacion = identificacion,
                Estado         = nuevoEstado
            };
            var resp = _client.CambiarEstadoUsuario(req);
            return new RespuestaWS { Resultado = resp.Resultado, Mensaje = resp.Mensaje };
        }
#else
        // ---- STUB para compilar sin referencia ----
        public UsuarioDTO ObtenerPorIdentificacion(string identificacion) =>
            throw new System.InvalidOperationException(
                "Falta la referencia de servicio 'RefUsuarios'. Agrega el Connected Service y activa el símbolo HAS_REFUSUARIOS.");

        public RespuestaWS ModificarUsuario(UsuarioDTO dto) =>
            throw new System.InvalidOperationException(
                "Falta la referencia de servicio 'RefUsuarios'.");

        public RespuestaWS CambiarEstado(string identificacion, string nuevoEstado) =>
            throw new System.InvalidOperationException(
                "Falta la referencia de servicio 'RefUsuarios'.");
#endif
    }
}
