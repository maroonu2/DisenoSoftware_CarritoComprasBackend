using Microsoft.AspNetCore.Mvc;
using ShoppingCartBackend.Application;

namespace ShoppingCartBackend.Controllers;

/// <summary>
/// Controlador REST del Historial de Acciones (Adaptador de Entrada — Arquitectura Hexagonal).
/// Expone el registro auditado de todas las operaciones realizadas sobre los carritos.
/// Patron Command/Audit Log: cada ADD, REMOVE y UPDATE queda trazado.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HistoryController : ControllerBase
{
    private readonly ActionLogService _logService;

    public HistoryController(ActionLogService logService)
    {
        _logService = logService;
    }

    // GET api/history
    // Obtener todo el historial de acciones (todas las operaciones de todos los usuarios)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _logService.GetAllAsync();
        return Ok(logs);
    }

    // GET api/history/user/{userId}
    // Obtener el historial de acciones de un usuario especifico
    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        var logs = await _logService.GetByUserAsync(userId);
        return Ok(logs);
    }

    // DELETE api/history
    // Limpiar todo el historial de acciones
    [HttpDelete]
    public async Task<IActionResult> Clear()
    {
        await _logService.ClearAsync();
        return NoContent();
    }
}
