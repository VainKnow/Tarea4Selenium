using AppProductos.Models;
using AppProductos.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppProductos.Pages.Productos;

public class EditModel : PageModel
{
    private readonly ProductoService _servicio;

    public EditModel(ProductoService servicio)
    {
        _servicio = servicio;
    }

    [BindProperty]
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

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _servicio.Actualizar(Producto);
        return RedirectToPage("Index");
    }
}