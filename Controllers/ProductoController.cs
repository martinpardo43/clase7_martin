using Microsoft.AspNetCore.Mvc;
using webapii.Models;
using webapii.Services;

namespace webapii.Controllers;

// Creando las rutas
[ApiController]
[Route("api/[controller]")]
public class ProductoController : ControllerBase
{
    private readonly ProductoService _productoService;
    public ProductoController(ProductoService productoService)
    {
        _productoService = productoService;
    }
    // Obtener todos los datos en la ruta
    [HttpGet]
    public ActionResult<List<Producto>> Get()
    {
        return _productoService.ObtenerTodos();
    }

}