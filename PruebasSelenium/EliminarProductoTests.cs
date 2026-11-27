using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class EliminarProductoTests : PruebaBase
{
    private string nombreProducto = "";

    [SetUp]
    public void PrepararProducto()
    {
        IniciarSesion("admin", "Admin123");
        nombreProducto = "Mouse" + Guid.NewGuid().ToString("N").Substring(0, 8);
        CrearProductoPorFormulario(nombreProducto, "15.00", "3");
    }

    // Métodos de ayuda 

    private void AbrirConfirmacionDeEliminar(string nombre)
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos");

        var enlace = driver.FindElement(By.XPath(
            $"//table[@id='tablaProductos']//tr[td[2][normalize-space()='{nombre}']]//a[contains(@class,'btn-danger')]"));
        ClicSeguro(enlace);
        EsperarCambioDePagina(enlace);
    }

    private string TextoDeLaTabla()
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos");
        return driver.FindElement(By.Id("tablaProductos")).Text;
    }

    // Camino feliz

    [Test]
    public void HU05_CaminoFeliz_ConfirmarEliminaElProducto()
    {
        AbrirConfirmacionDeEliminar(nombreProducto);

        Assert.That(driver.FindElement(By.Id("textoConfirmacion")).Text,
            Does.Contain(nombreProducto));

        var confirmar = driver.FindElement(By.Id("btnConfirmarEliminar"));
        ClicSeguro(confirmar);
        EsperarCambioDePagina(confirmar);

        Assert.That(driver.Url, Does.EndWith("/Productos"));
        Assert.That(driver.FindElement(By.Id("tablaProductos")).Text,
            Does.Not.Contain(nombreProducto));
    }

    // Prueba negativa

    [Test]
    public void HU05_Negativa_CancelarNoEliminaElProducto()
    {
        AbrirConfirmacionDeEliminar(nombreProducto);

        var cancelar = driver.FindElement(By.Id("btnCancelar"));
        ClicSeguro(cancelar);
        EsperarCambioDePagina(cancelar);

        Assert.That(driver.Url, Does.EndWith("/Productos"));
        Assert.That(driver.FindElement(By.Id("tablaProductos")).Text,
            Does.Contain(nombreProducto));
    }

    // Prueba de límites
    [Test]
    public void HU05_Limites_EliminarElUnicoProductoDejaLaListaVacia()
    {
        VaciarLista();

        var unico = "Unico" + Guid.NewGuid().ToString("N").Substring(0, 8);
        CrearProductoPorFormulario(unico, "9.99", "1");

        AbrirConfirmacionDeEliminar(unico);
        var confirmar = driver.FindElement(By.Id("btnConfirmarEliminar"));
        ClicSeguro(confirmar);
        EsperarCambioDePagina(confirmar);

        var filas = driver.FindElements(By.CssSelector("#tablaProductos tbody tr"));

        Assert.That(driver.Url, Does.EndWith("/Productos"));
        Assert.That(driver.FindElement(By.Id("tablaProductos")).Displayed, Is.True);
        Assert.That(filas.Count, Is.EqualTo(0));
    }
}