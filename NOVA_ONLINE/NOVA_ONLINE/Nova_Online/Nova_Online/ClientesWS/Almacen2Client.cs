using System;
using System.Threading.Tasks;
using Nova_Online.Modelos;


namespace Nova_Online.ClientesWS
{
    public class Almacen2Client
    {
        // --- Sincrónico (útil para WinForms) ---
        public MantenerProveedorResponseDto MantenerProveedor(MantenerProveedorRequestDto dto)
        {
            // Normaliza tipo a "Agregar|Modificar|Estado"
            var tipo = (dto.TipoTransaccion ?? "").Trim();
            if (tipo == "1") tipo = "Agregar";
            else if (tipo == "2") tipo = "Modificar";
            else if (tipo == "3") tipo = "Estado";

            // Construye el request del proxy generado
            var req = new RefAlmacen2.MantenerProveedorRequest
            {
                TipoTransaccion = tipo,
                CedulaJuridica = dto.CedulaJuridica?.Trim(),
                NombreEmpresa = dto.NombreEmpresa?.Trim(),
                NombreContacto = dto.NombreContacto?.Trim(),
                Telefono = dto.Telefono?.Trim(),
                Correo = dto.Correo?.Trim(),
                Estado = dto.Estado ? "A" : "I"
            };

            using (var client = new RefAlmacen2.Almacen2ServiceClient())
            {
                var resp = client.MantenerProveedor(req);
                return new MantenerProveedorResponseDto
                {
                    Resultado = resp.Resultado,
                    Mensaje = resp.Mensaje
                };
            }
        }

        // --- Asíncrónico (si tu proxy sólo expone métodos async) ---
        public async Task<MantenerProveedorResponseDto> MantenerProveedorAsync(MantenerProveedorRequestDto dto)
        {
            var tipo = (dto.TipoTransaccion ?? "").Trim();
            if (tipo == "1") tipo = "Agregar";
            else if (tipo == "2") tipo = "Modificar";
            else if (tipo == "3") tipo = "Estado";

            var req = new RefAlmacen2.MantenerProveedorRequest
            {
                TipoTransaccion = tipo,
                CedulaJuridica = dto.CedulaJuridica?.Trim(),
                NombreEmpresa = dto.NombreEmpresa?.Trim(),
                NombreContacto = dto.NombreContacto?.Trim(),
                Telefono = dto.Telefono?.Trim(),
                Correo = dto.Correo?.Trim(),
                Estado = dto.Estado ? "A" : "I"
            };

            using (var client = new RefAlmacen2.Almacen2ServiceClient())
            {
                var resp = await client.MantenerProveedorAsync(req);
                return new MantenerProveedorResponseDto
                {
                    Resultado = resp.Resultado,
                    Mensaje = resp.Mensaje
                };
            }
        }
    }
}
