using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace PruebasSelenium;

[SetUpFixture]
public class ReporteGlobal
{
    public static ExtentReports Extent = null!;
    public static string CarpetaReportes = "";
    public static string CarpetaCapturas = "";

    [OneTimeSetUp]
    public void Inicio()
    {
        CarpetaReportes = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Reportes"));
        CarpetaCapturas = Path.Combine(CarpetaReportes, "capturas");
        Directory.CreateDirectory(CarpetaCapturas);

        foreach (var archivo in Directory.GetFiles(CarpetaCapturas))
        {
            File.Delete(archivo);
        }

        var spark = new ExtentSparkReporter(Path.Combine(CarpetaReportes, "ReporteTarea4.html"));
        spark.Config.DocumentTitle = "Tarea 4 - Pruebas Automatizadas con Selenium";
        spark.Config.ReportName = "Reporte de ejecución - AppProductos";

        Extent = new ExtentReports();
        Extent.AttachReporter(spark);
        Extent.AddSystemInfo("Lenguaje", "C# (.NET)");
        Extent.AddSystemInfo("Librería", "Selenium WebDriver + NUnit");
        Extent.AddSystemInfo("Navegador", "Google Chrome");
    }

    [OneTimeTearDown]
    public void Fin()
    {
        Extent.Flush();
    }
}