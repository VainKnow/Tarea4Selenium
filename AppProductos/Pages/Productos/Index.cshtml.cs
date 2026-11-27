using AppProductos.Models;
using AppProductos.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppProductos.Pages.Productos;

public class IndexModel : PageModel
{
    private readonly ProductoService _servicio;

    public IndexModel(ProductoService servicio)
    {
        _servicio = servicio;
    }

    public List<Producto> Productos { get; set; } = new();

    public void OnGet()
    {
        Productos = _servicio.ObtenerTodos();
    }
}