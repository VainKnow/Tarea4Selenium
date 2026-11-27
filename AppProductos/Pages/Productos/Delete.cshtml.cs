using AppProductos.Models;
using AppProductos.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppProductos.Pages.Productos;

public class DeleteModel : PageModel
{
    private readonly ProductoService _servicio;

    public DeleteModel(ProductoService servicio)
    {
        _servicio = servicio;
    }

    public Producto Producto { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var existente = _servicio.ObtenerPorId(id);
        if (existente == null)
        {
            return NotFound();
        }

        Producto = existente;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        _servicio.Eliminar(id);
        return RedirectToPage("Index");
    }
}