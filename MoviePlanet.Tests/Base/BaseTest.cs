using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;
using System.Drawing;
using MoviePlanet.Tests.Base;

namespace MoviePlanet.Tests.Base
{
    public class BaseTest
    {
        protected IWebDriver driver = null!;
        protected WebDriverWait wait = null!;

        protected string BaseUrl = "http://localhost:5018";

        protected string Email = "user3@gmail.com";
        protected string Password = "User1412@";

        [SetUp]
        public void ConfigurarPrueba()
        {
            ReporteManager.CrearTest(
                TestContext.CurrentContext.Test.Name
            );

            ChromeOptions options = new ChromeOptions();

            driver = new ChromeDriver(options);

            driver.Manage().Window.Size = new Size(1365, 900);
            driver.Manage().Window.Position = new Point(0, 0);

            wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(10)
            );

            driver.Navigate().GoToUrl(BaseUrl);
        }

        protected IWebElement EsperarElemento(By selector)
        {
            return wait.Until(d =>
            {
                IWebElement elemento = d.FindElement(selector);

                return elemento.Displayed ? elemento : null;
            })!;
        }

        protected void IniciarSesion()
        {
            driver.FindElement(By.Id("email"))
                .SendKeys(Email);

            driver.FindElement(By.Id("password"))
                .SendKeys(Password);

            driver.FindElement(
                By.CssSelector("#loginForm button[type='submit']")
            ).Click();

            wait.Until(d =>
                d.Url.Contains("dashboard.html")
            );
        }

        [TearDown]
        public void FinalizarPrueba()
        {
            string? capturaRelativa = null;

            try
            {
                if (driver != null)
                {
                    string carpetaEvidencias = Path.Combine(
                        TestContext.CurrentContext.WorkDirectory,
                        "Evidencias"
                    );

                    string carpetaCapturas = Path.Combine(
                        carpetaEvidencias,
                        "Screenshots"
                    );

                    Directory.CreateDirectory(carpetaCapturas);

                    string nombre = string.Concat(
                        TestContext.CurrentContext.Test.Name
                            .Select(c =>
                                Path.GetInvalidFileNameChars()
                                    .Contains(c) ? '_' : c)
                    );

                    nombre += "_" +
                        DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");

                    string ruta = Path.Combine(
                        carpetaCapturas,
                        nombre + ".png"
                    );

                    ((ITakesScreenshot)driver)
                        .GetScreenshot()
                        .SaveAsFile(ruta);

                    capturaRelativa = Path.Combine(
                        "Screenshots",
                        nombre + ".png"
                    ).Replace("\\", "/");
                }
            }
            catch (Exception ex)
            {
                TestContext.WriteLine(
                    "No se pudo guardar la captura: " + ex.Message
                );
            }
            finally
            {
                try
                {
                    var resultado = TestContext.CurrentContext.Result;

                    ReporteManager.RegistrarResultado(
                        resultado.Outcome.Status,
                        resultado.Message,
                        capturaRelativa
                    );
                }
                finally
                {
                    try
                    {
                        driver?.Quit();
                    }
                    finally
                    {
                        driver?.Dispose();
                    }
                }
            }
        }
    }
}
