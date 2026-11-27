using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class EditarProductoTests : PruebaBase
{
    private string nombreOriginal = "";

    [SetUp]
    public void PrepararProducto()
    {
        IniciarSesion("admin", "Admin123");
        nombreOriginal = "Teclado" + Guid.NewGuid().ToString("N").Substring(0, 8);
        CrearProductoPorFormulario(nombreOriginal, "25.50", "7");
    }

    // Métodos de ayuda

    private static string NombreUnico(int largo) =>
        (Guid.NewGuid().ToString("N") + new string('x', 50)).Substring(0, largo);

    private void AbrirEdicion(string nombre)
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos");

        var enlace = driver.FindElement(By.XPath(
            $"//table[@id='tablaProductos']//tr[td[2][normalize-space()='{nombre}']]//a[contains(@class,'btn-primary')]"));
            ClicSeguro(enlace);
        EsperarCambioDePagina(enlace);
    }

    private void GuardarNombre(string nombre)
    {
        var campo = driver.FindElement(By.Id("Nombre"));
        campo.Clear();
        campo.SendKeys(nombre);

        var boton = driver.FindElement(By.Id("btnGuardar"));
        boton.Click();
        EsperarCambioDePagina(boton);
    }

    private string TextoDeLaTabla()
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos");
        return driver.FindElement(By.Id("tablaProductos")).Text;
    }

    // Camino feliz 

    [Test]
    public void HU04_CaminoFeliz_CambiarNombreSeVeEnLaLista()
    {
        var nombreNuevo = "Editado" + Guid.NewGuid().ToString("N").Substring(0, 8);

        AbrirEdicion(nombreOriginal);
        GuardarNombre(nombreNuevo);

        Assert.That(driver.Url, Does.EndWith("/Productos"));
        var tabla = driver.FindElement(By.Id("tablaProductos")).Text;
        Assert.That(tabla, Does.Contain(nombreNuevo));
        Assert.That(tabla, Does.Not.Contain(nombreOriginal));
    }

    // Prueba negativa

    [Test]
    public void HU04_Negativa_NombreVacioNoCambiaElProducto()
    {
        AbrirEdicion(nombreOriginal);
        GuardarNombre("");

        Assert.That(driver.Url, Does.Contain("/Productos/Edit"));
        Assert.That(driver.FindElement(By.Id("errorNombre")).Text,
            Does.Contain("El nombre es obligatorio"));

        Assert.That(TextoDeLaTabla(), Does.Contain(nombreOriginal));
    }

    // Pruebas de límites

    [Test]
    public void HU04_Limites_NombreDe50CaracteresSeGuarda()
    {
        var nombre50 = NombreUnico(50);

        AbrirEdicion(nombreOriginal);
        GuardarNombre(nombre50);

        Assert.That(driver.Url, Does.EndWith("/Productos"));
        Assert.That(driver.FindElement(By.Id("tablaProductos")).Text, Does.Contain(nombre50));
    }

    [Test]
    public void HU04_Limites_NombreDe51CaracteresSeRechaza()
    {
        AbrirEdicion(nombreOriginal);
        GuardarNombre(NombreUnico(51));

        Assert.That(driver.Url, Does.Contain("/Productos/Edit"));
        Assert.That(driver.FindElement(By.Id("errorNombre")).Text, Does.Contain("entre 3 y 50"));

        Assert.That(TextoDeLaTabla(), Does.Contain(nombreOriginal));
    }
}