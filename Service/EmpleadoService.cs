using ApiTest2.Models;
using ApiTest2.Data;
using ApiTest2.Utils;
using Microsoft.EntityFrameworkCore;

namespace ApiTest2.Service;

public class EmpleadoService
{
    private readonly AppDbContext _context;
    private readonly Cifrado _cifrado;
    public EmpleadoService(AppDbContext context, Cifrado cifrado)
    {
        _context = context;
        _cifrado = cifrado;
    }
    public async Task<Empleado> CrearEmpleadoAsync(CrearEmpleadoRequest request)
    {
        var empleado = new Empleado
        {
            Nombre = request.Nombre,
            Usuario = request.Usuario,
            Correo = request.Correo
        };
        empleado.PasswordHash = _cifrado.CrearHash(empleado, request.Password);
        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();
        return empleado;
    }

    public async Task<Empleado?> ConsultarempleadoxIDAsync(int id)
    {
        return await _context.Empleados.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<Empleado>?> ConsultarempleadosAsync()
    {
        return await _context.Empleados.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ActualizarEmpleadoAsync(int id, CrearEmpleadoRequest request)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null)
        {
            return false;
        }
        empleado.Nombre = request.Nombre;
        empleado.Usuario = request.Usuario;
        empleado.Correo = request.Correo;
        empleado.PasswordHash = _cifrado.CrearHash(empleado, request.Password);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarEmpleadoAsync(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null)
        {
            return false;
        }
        _context.Empleados.Remove(empleado);
        await _context.SaveChangesAsync();
        return true;
    }
}
