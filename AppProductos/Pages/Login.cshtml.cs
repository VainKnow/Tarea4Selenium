using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppProductos.Pages;

public class LoginModel : PageModel
{
    [BindProperty] public string Usuario { get; set; } = "";
    [BindProperty] public string Clave { get; set; } = "";
    public string Mensaje { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (Usuario == "admin" && Clave == "Admin123")
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, Usuario) };
            var identity = new ClaimsIdentity(claims, "Cookies");
            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));
            return RedirectToPage("/Index");
        }

        Mensaje = "Usuario o contraseña incorrectos";
        return Page();
    }
}