using AventStack.ExtentReports;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PruebasSelenium;

public abstract class PruebaBase
{
    protected IWebDriver driver = null!;
    protected ExtentTest test = null!;
    protected const string UrlBase = "http://localhost:5084";

    [SetUp]
    public void Iniciar()
    {
        var nombre = TestContext.CurrentContext.Test.Name;
        test = ReporteGlobal.Extent.CreateTest(nombre);
        test.AssignCategory(nombre.Split('_')[0]);

        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
    }

    [TearDown]
    public void Cerrar()
    {
        try
        {
            CapturarPantalla();
        }
        catch (Exception ex)
        {
            test.Warning("No se pudo tomar la captura: " + ex.Message);
        }

        driver.Quit();
        driver.Dispose();
    }

    private void CapturarPantalla()
    {
        var nombre = TestContext.CurrentContext.Test.Name;
        var estado = TestContext.CurrentContext.Result.Outcome.Status;

        var captura = ((ITakesScreenshot)driver).GetScreenshot();

        var archivo = string.Concat(nombre.Select(
            c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)) + ".png";
        captura.SaveAsFile(Path.Combine(ReporteGlobal.CarpetaCapturas, archivo));

        var media = MediaEntityBuilder
            .CreateScreenCaptureFromBase64String(captura.AsBase64EncodedString, nombre)
            .Build();

        if (estado == TestStatus.Failed)
        {
            test.Fail(TestContext.CurrentContext.Result.Message ?? "La prueba falló", media);
        }
        else
        {
            test.Pass("La prueba pasó correctamente", media);
        }
    }

    protected void EsperarHasta(Func<bool> condicion, int segundos = 5)
    {
        var limite = DateTime.Now.AddSeconds(segundos);
        while (DateTime.Now < limite)
        {
            try
            {
                if (condicion()) return;
            }
            catch (WebDriverException)
            {
            }
            Thread.Sleep(200);
        }
    }

    protected void EsperarCambioDePagina(IWebElement elementoViejo)
    {
        EsperarHasta(() =>
        {
            try
            {
                _ = elementoViejo.Enabled;
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });
    }

    protected void ClicSeguro(IWebElement elemento)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center'});", elemento);
        Thread.Sleep(200);
        elemento.Click();
    }

    protected void IniciarSesion(string usuario, string clave)
    {
        driver.Navigate().GoToUrl(UrlBase + "/Login");
        driver.FindElement(By.Id("Usuario")).SendKeys(usuario);
        driver.FindElement(By.Id("Clave")).SendKeys(clave);

        var boton = driver.FindElement(By.Id("btnLogin"));
        boton.Click();
        EsperarCambioDePagina(boton);
    }

    protected void CrearProductoPorFormulario(string nombre, string precio, string cantidad)
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos/Create");

        var campoNombre = driver.FindElement(By.Id("Nombre"));
        campoNombre.Clear();
        campoNombre.SendKeys(nombre);

        var campoPrecio = driver.FindElement(By.Id("Precio"));
        campoPrecio.Clear();
        campoPrecio.SendKeys(precio);

        var campoCantidad = driver.FindElement(By.Id("Cantidad"));
        campoCantidad.Clear();
        campoCantidad.SendKeys(cantidad);

        var boton = driver.FindElement(By.Id("btnGuardar"));
        boton.Click();
        EsperarCambioDePagina(boton);
    }

    protected void VaciarLista()
    {
        driver.Navigate().GoToUrl(UrlBase + "/Productos");

        while (true)
        {
            var botones = driver.FindElements(By.CssSelector("#tablaProductos a.btn-danger"));
            if (botones.Count == 0) break;

            ClicSeguro(botones[0]);
            var confirmar = driver.FindElement(By.Id("btnConfirmarEliminar"));
            ClicSeguro(confirmar);
            EsperarCambioDePagina(confirmar);
        }
    }
}