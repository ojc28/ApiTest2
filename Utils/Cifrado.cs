using ApiTest2.Models;
using Microsoft.AspNetCore.Identity;

namespace ApiTest2.Utils;

public class Cifrado(IPasswordHasher<Empleado> hasher)
{
    public string CrearHash(Empleado empleado, string password) => hasher.HashPassword(empleado, password);

    public bool Verificar(Empleado empleado, string password) => hasher.VerifyHashedPassword(empleado, empleado.PasswordHash, password)!=PasswordVerificationResult.Failed;
}
