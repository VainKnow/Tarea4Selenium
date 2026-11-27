using OpenQA.Selenium;

namespace PruebasSelenium;

[TestFixture]
public class LoginTests : PruebaBase
{
    [Test]
    public void HU01_CaminoFeliz_LoginCorrecto()
    {
        IniciarSesion("admin", "Admin123");

        Assert.That(driver.Url, Does.Not.Contain("/Login"));
    }

    [Test]
    public void HU01_Negativa_ClaveIncorrecta()
    {
        IniciarSesion("admin", "claveMala");

        var mensaje = driver.FindElement(By.Id("mensaje")).Text;
        Assert.That(mensaje, Is.EqualTo("Usuario o contraseña incorrectos"));
        Assert.That(driver.Url, Does.Contain("/Login"));
    }

    [Test]
    public void HU01_Negativa_CamposVacios()
    {
        IniciarSesion("", "");

        var mensaje = driver.FindElement(By.Id("mensaje")).Text;
        Assert.That(mensaje, Is.EqualTo("Usuario o contraseña incorrectos"));
    }

    [Test]
    public void HU01_Limites_CamposDe200Caracteres()
    {
        var textoLargo = new string('a', 200);
        IniciarSesion(textoLargo, textoLargo);

        var mensaje = driver.FindElement(By.Id("mensaje")).Text;
        Assert.That(mensaje, Is.EqualTo("Usuario o contraseña incorrectos"));
        Assert.That(driver.Url, Does.Contain("/Login"));
    }
}