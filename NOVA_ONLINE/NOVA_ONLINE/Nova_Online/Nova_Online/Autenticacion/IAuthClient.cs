using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Nova_Online/Auth/IAuthClient.cs
using Nova_Online.Modelos;

namespace Nova_Online.Autenticacion
{
    public interface IAuthClient
    {
        LoginDto.LoginResponse Login(LoginDto.LoginRequest req);
    }
}
