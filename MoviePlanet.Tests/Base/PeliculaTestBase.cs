
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace MoviePlanet.Tests.Base
{
    public class PeliculaTestBase : BaseTest
    {
        protected string TituloPrueba = string.Empty;

        [SetUp]
        public void GenerarTituloPrueba()
        {
            TituloPrueba = "PeliculaTest_" +
                Guid.NewGuid().ToString("N").Substring(0, 8);
        }

        protected void AbrirCatalogo()
        {
            IniciarSesion();

            driver.FindElement(
                By.CssSelector("a[data-view='catalogo']")
            ).Click();

            wait.Until(d =>
                d.FindElement(By.Id("viewCatalogo")).Displayed
            );
        }

        protected void AbrirFormulario()
        {
            var botones = driver.FindElements(
                By.CssSelector(".js-open-create-movie")
            );

            botones.First(b => b.Displayed).Click();

            wait.Until(d =>
                d.FindElement(By.Id("movieModalBackdrop"))
                    .GetAttribute("class")!.Contains("is-open")
            );
        }

        protected void CompletarFormulario(
            string titulo,
            string genero = "Ciencia ficción",
            string anio = "2020",
            string duracion = "120",
            string rating = "8",
            string descripcion = "Película de prueba Selenium"
        )
        {
            driver.FindElement(By.Id("movieTitulo")).Clear();
            driver.FindElement(By.Id("movieTitulo")).SendKeys(titulo);

            driver.FindElement(By.Id("movieGenero")).Clear();
            driver.FindElement(By.Id("movieGenero")).SendKeys(genero);

            driver.FindElement(By.Id("movieFechaDeSalida")).Clear();
            driver.FindElement(By.Id("movieFechaDeSalida")).SendKeys(anio);

            driver.FindElement(By.Id("movieDuracion")).Clear();
            driver.FindElement(By.Id("movieDuracion")).SendKeys(duracion);

            driver.FindElement(By.Id("movieRating")).Clear();
            driver.FindElement(By.Id("movieRating")).SendKeys(rating);

            driver.FindElement(By.Id("movieDescripcion")).Clear();
            driver.FindElement(By.Id("movieDescripcion")).SendKeys(descripcion);
        }

        protected IWebElement BuscarFila(string titulo)
        {
            return wait.Until(d =>
            {
                try
                {
                    var filas = d.FindElements(
                        By.CssSelector("#moviesTableBody tr")
                    );

                    foreach (var fila in filas)
                    {
                        var celdas = fila.FindElements(
                            By.TagName("td")
                        );

                        if (celdas.Count > 0 &&
                            celdas[0].Text.Contains(titulo))
                        {
                            return fila;
                        }
                    }

                    return null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            })!;
        }

        protected void CrearPeliculaDePrueba()
        {
            AbrirFormulario();

            CompletarFormulario(TituloPrueba);

            driver.FindElement(By.Id("saveMovieButton")).Click();

            wait.Until(d => BuscarFila(TituloPrueba) != null);
        }

        protected void EsperarModalCerrado()
        {
            wait.Until(d =>
                !d.FindElement(By.Id("movieModalBackdrop"))
                    .GetAttribute("class")!.Contains("is-open")
            );
        }
    }
}
