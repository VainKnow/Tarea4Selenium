using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class ListaProductosTests : PruebaBase
{
    private static string NombreUnico() =>
        "Monitor" + Guid.NewGuid().ToString("N").Substring(0, 8);

    // Camino feliz

    [Test]
    public void HU03_CaminoFeliz_TablaMuestraLosDatosDelProducto()
    {
        IniciarSesion("admin", "Admin123");
        var nombre = NombreUnico();
        CrearProductoPorFormulario(nombre, "120.75", "4");

        var tabla = driver.FindElement(By.Id("tablaProductos"));
        Assert.That(tabla.Text, Does.Contain("Id"));
        Assert.That(tabla.Text, Does.Contain("Nombre"));
        Assert.That(tabla.Text, Does.Contain("Precio"));
        Assert.That(tabla.Text, Does.Contain("Cantidad"));

        var fila = driver.FindElement(
            By.XPath($"//table[@id='tablaProductos']//tr[td[2][normalize-space()='{nombre}']]"));
        var celdas = fila.FindElements(By.TagName("td"));

        Assert.That(int.Parse(celdas[0].Text), Is.GreaterThan(0));
        Assert.That(celdas[1].Text, Is.EqualTo(nombre));
        Assert.That(celdas[2].Text, Is.EqualTo("120.75"));
        Assert.That(celdas[3].Text, Is.EqualTo("4"));
    }

    // Prueba negativa 

    [Test]
    public void HU03_Negativa_SinSesionRedirigeAlLogin()
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos");

        Assert.That(driver.Url, Does.Contain("/Login"));
    }

    // Pruebas de límites 

    [Test]
    public void HU03_Limites_ListaVaciaSeMuestraSinFilas()
    {
        IniciarSesion("admin", "Admin123");
        VaciarLista();

        driver.Navigate().GoToUrl(UrlBase + "/Productos");
        var filas = driver.FindElements(By.CssSelector("#tablaProductos tbody tr"));

        Assert.That(driver.FindElement(By.Id("tablaProductos")).Displayed, Is.True);
        Assert.That(filas.Count, Is.EqualTo(0));
    }

    [Test]
    public void HU03_Limites_VeinteProductosAparecenTodos()
    {
        IniciarSesion("admin", "Admin123");
        var lote = Guid.NewGuid().ToString("N").Substring(0, 8);

        for (int i = 1; i <= 20; i++)
        {
            CrearProductoPorFormulario($"{lote}-{i:00}", "10", "1");
        }

        var textoTabla = driver.FindElement(By.Id("tablaProductos")).Text;
        for (int i = 1; i <= 20; i++)
        {
            Assert.That(textoTabla, Does.Contain($"{lote}-{i:00}"));
        }
    }
}