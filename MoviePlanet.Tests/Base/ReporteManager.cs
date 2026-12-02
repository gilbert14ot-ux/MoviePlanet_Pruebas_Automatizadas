using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework.Interfaces;
using System;
using System.IO;
using System.Threading;

namespace MoviePlanet.Tests.Base
{
    public static class ReporteManager
    {
        private static ExtentReports? extent;
        private static readonly ThreadLocal<ExtentTest?> testActual = new();

        public static void Inicializar()
        {
            string carpeta = Path.Combine(
                TestContext.CurrentContext.WorkDirectory,
                "Evidencias"
            );

            Directory.CreateDirectory(carpeta);

            string rutaReporte = Path.Combine(
                carpeta,
                "Reporte.html"
            );

            ExtentSparkReporter spark = new ExtentSparkReporter(
                rutaReporte
            );

            extent = new ExtentReports();
            extent.AttachReporter(spark);

            extent.AddSystemInfo("Proyecto", "MoviePlanet");
            extent.AddSystemInfo("Herramienta", "Selenium WebDriver");
            extent.AddSystemInfo("Framework", "NUnit");
        }

        public static void CrearTest(string nombre)
        {
            testActual.Value = extent!.CreateTest(nombre);
        }

        public static void RegistrarResultado(
            TestStatus estado,
            string? mensaje,
            string? captura
        )
        {
            ExtentTest? test = testActual.Value;

            if (test == null)
                return;

            if (!string.IsNullOrEmpty(captura))
            {
                test.AddScreenCaptureFromPath(captura);
            }

            switch (estado)
            {
                case TestStatus.Passed:
                    test.Pass("Prueba ejecutada correctamente.");
                    break;

                case TestStatus.Failed:
                    test.Fail(mensaje ?? "La prueba falló.");
                    break;

                case TestStatus.Skipped:
                    test.Skip(mensaje ?? "Prueba omitida.");
                    break;

                default:
                    test.Info(mensaje ?? "Prueba finalizada.");
                    break;
            }

            testActual.Value = null;
        }

        public static void Finalizar()
        {
            extent?.Flush();
        }
    }
}
