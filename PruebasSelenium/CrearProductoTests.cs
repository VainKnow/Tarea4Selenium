using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class CrearProductoTests : PruebaBase
{
    [SetUp]
    public void IrAlFormulario()
    {
        IniciarSesion("admin", "Admin123");
        driver.Navigate().GoToUrl(UrlBase + "/Productos/Create");
    }

    // ---------- Métodos de ayuda ----------

    private static string NombreUnico(int largo) =>
        (Guid.NewGuid().ToString("N") + new string('x', 50)).Substring(0, largo);

    private void Escribir(string id, string texto)
    {
        var campo = driver.FindElement(By.Id(id));
        campo.Clear();
        campo.SendKeys(texto);
    }

    private void Guardar(string nombre, string precio, string cantidad)
    {
        Escribir("Nombre", nombre);
        Escribir("Precio", precio);
        Escribir("Cantidad", cantidad);

        var boton = driver.FindElement(By.Id("btnGuardar"));
        boton.Click();
        EsperarCambioDePagina(boton);
    }

    private void AfirmarProductoCreado(string nombre)
    {
        Assert.That(driver.Url, Does.EndWith("/Productos"));
        Assert.That(driver.FindElement(By.Id("tablaProductos")).Text, Does.Contain(nombre));
    }

    private void AfirmarRechazo(string idError, string textoEsperado)
    {
        Assert.That(driver.Url, Does.Contain("/Productos/Create"));
        Assert.That(driver.FindElement(By.Id(idError)).Text, Does.Contain(textoEsperado));
    }

    // ---------- Camino feliz ----------

    [Test]
    public void HU02_CaminoFeliz_CrearProductoValido()
    {
        var nombre = NombreUnico(10);
        Guardar(nombre, "850.50", "10");

        AfirmarProductoCreado(nombre);
    }

    // ---------- Pruebas negativas ----------

    [Test]
    public void HU02_Negativa_NombreVacio()
    {
        Guardar("", "10", "5");

        AfirmarRechazo("errorNombre", "El nombre es obligatorio");
    }

    [TestCase("0")]
    [TestCase("-5")]
    public void HU02_Negativa_PrecioCeroONegativo(string precio)
    {
        Guardar(NombreUnico(10), precio, "5");

        AfirmarRechazo("errorPrecio", "El precio debe estar entre");
    }

    // ---------- Pruebas de límites ----------

    [TestCase(3)]
    [TestCase(50)]
    public void HU02_Limites_NombreValido(int largo)
    {
        var nombre = NombreUnico(largo);
        Guardar(nombre, "10", "5");

        AfirmarProductoCreado(nombre);
    }

    [TestCase(2)]
    [TestCase(51)]
    public void HU02_Limites_NombreInvalido(int largo)
    {
        Guardar(NombreUnico(largo), "10", "5");

        AfirmarRechazo("errorNombre", "entre 3 y 50");
    }

    [TestCase("0.01", "0")]
    [TestCase("1000000", "10000")]
    public void HU02_Limites_PrecioYCantidadValidos(string precio, string cantidad)
    {
        var nombre = NombreUnico(10);
        Guardar(nombre, precio, cantidad);

        AfirmarProductoCreado(nombre);
    }

    [TestCase("1000001")]
    public void HU02_Limites_PrecioInvalido(string precio)
    {
        Guardar(NombreUnico(10), precio, "5");

        AfirmarRechazo("errorPrecio", "El precio debe estar entre");
    }

    [TestCase("-1")]
    [TestCase("10001")]
    public void HU02_Limites_CantidadInvalida(string cantidad)
    {
        Guardar(NombreUnico(10), "10", cantidad);

        AfirmarRechazo("errorCantidad", "La cantidad debe estar entre");
    }
}