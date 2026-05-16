using Microsoft.AspNetCore.Mvc;
using ShoppingCartBackend.Infrastructure;

namespace ShoppingCartBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly FileService _fileService;
    private readonly ProductRepository _productRepo;

    public CatalogController(FileService fileService, ProductRepository productRepo)
    {
        _fileService = fileService;
        _productRepo = productRepo;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadCatalog()
    {
        // Por simplicidad para el taller, asumimos que el archivo está en la raíz
        // En un caso real, aquí recibirías un IFormFile
        string path = Path.Combine(Directory.GetCurrentDirectory(), "catalogo.csv");

        if (!System.IO.File.Exists(path))
            return NotFound("No encontré el archivo catalogo.csv en la raíz del proyecto.");

        var products = _fileService.LoadCatalogFromFile(path);
        await _productRepo.SaveBulkAsync(products);

        return Ok(new { message = $"{products.Count} productos cargados exitosamente." });
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _productRepo.GetAllAsync();
        return Ok(products);
    }
}