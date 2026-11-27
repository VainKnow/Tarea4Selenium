using AppProductos.Models;

namespace AppProductos.Services;

public class ProductoService
{
    private readonly List<Producto> _productos = new();
    private int _siguienteId = 1;

    public List<Producto> ObtenerTodos() => _productos.ToList();

    public Producto? ObtenerPorId(int id) => _productos.FirstOrDefault(p => p.Id == id);

    public void Agregar(Producto producto)
    {
        producto.Id = _siguienteId++;
        _productos.Add(producto);
    }

    public void Actualizar(Producto producto)
    {
        var existente = ObtenerPorId(producto.Id);
        if (existente == null) return;
        existente.Nombre = producto.Nombre;
        existente.Precio = producto.Precio;
        existente.Cantidad = producto.Cantidad;
    }

    public void Eliminar(int id)
    {
        var existente = ObtenerPorId(id);
        if (existente != null) _productos.Remove(existente);
    }
}