using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PruebasSelenium;

[TestFixture]
public class PruebaInicial
{
    private IWebDriver driver = null!;
    private const string UrlBase = "http://localhost:5084";

    [SetUp]
    public void Iniciar()
    {
        driver = new ChromeDriver();
    }

    [TearDown]
    public void Cerrar()
    {
        driver.Quit();
        driver.Dispose();
    }

    [Test]
    public void AbrirLogin_MuestraElFormulario()
    {
        driver.Navigate().GoToUrl(UrlBase + "/Login");

        Assert.That(driver.Title, Does.Contain("Iniciar sesión"));
    }
}