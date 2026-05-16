using Microsoft.AspNetCore.Mvc;
using ShoppingCartBackend.Application;
using ShoppingCartBackend.Domain;

namespace ShoppingCartBackend.Controllers;

/// <summary>
/// Controlador REST de Usuarios (Adaptador de Entrada — Arquitectura Hexagonal).
/// Expone los endpoints HTTP y delega la logica al UserService.
/// El controlador NO tiene logica de negocio: solo recibe, valida formato y responde.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    // POST api/users
    // Crear un nuevo usuario con ID, nombre, direccion, telefono y estado Active por defecto
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        try
        {
            var user = await _userService.CreateUserAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET api/users
    // Listar todos los usuarios
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();
        return Ok(users);
    }

    // GET api/users/{id}
    // Obtener un usuario por su ID
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user == null) return NotFound(new { error = $"Usuario {id} no encontrado." });
        return Ok(user);
    }

    // PATCH api/users/{id}/status
    // Cambiar el estado del usuario: Active <-> Inactive
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var updated = await _userService.UpdateStatusAsync(id, request.Status);
            if (!updated) return NotFound(new { error = $"Usuario {id} no encontrado." });
            return Ok(new { message = $"Estado actualizado a '{request.Status}' correctamente." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // DELETE api/users/{id}
    // Eliminar un usuario por ID
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _userService.DeleteAsync(id);
        if (!deleted) return NotFound(new { error = $"Usuario {id} no encontrado." });
        return Ok(new { message = "Usuario eliminado correctamente." });
    }
}
