using AppProductos.Models;
using AppProductos.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppProductos.Pages.Productos;

public class CreateModel : PageModel
{
    private readonly ProductoService _servicio;

    public CreateModel(ProductoService servicio)
    {
        _servicio = servicio;
    }

    [BindProperty]
    public Producto Producto { get; set; } = new();

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _servicio.Agregar(Producto);
        return RedirectToPage("Index");
    }
}