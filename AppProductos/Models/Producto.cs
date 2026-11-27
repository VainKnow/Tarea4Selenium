using System.ComponentModel.DataAnnotations;

namespace AppProductos.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres")]
    public string Nombre { get; set; } = "";

    [Range(0.01, 1000000, ErrorMessage = "El precio debe estar entre 0.01 y 1,000,000")]
    public decimal Precio { get; set; }

    [Range(0, 10000, ErrorMessage = "La cantidad debe estar entre 0 y 10,000")]
    public int Cantidad { get; set; }
}