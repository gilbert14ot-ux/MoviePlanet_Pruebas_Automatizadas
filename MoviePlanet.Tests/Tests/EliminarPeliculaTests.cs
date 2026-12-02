
using MoviePlanet.Tests.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace MoviePlanet.Tests.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class EliminarPeliculaTests : PeliculaTestBase
    {
        [Test]
        public void EliminarPelicula_ConfirmarEliminacion_EliminaRegistro()
        {
            AbrirCatalogo();

            CrearPeliculaDePrueba();

            IWebElement fila = BuscarFila(TituloPrueba);

            IWebElement botonEliminar = fila.FindElement(
                By.XPath(".//button[normalize-space()='Eliminar']")
            );

            PrepararBotonEliminar(botonEliminar);

            botonEliminar.Click();

            EsperarModalAbierto();

            driver.FindElement(
                By.Id("confirmDeleteButton")
            ).Click();

            wait.Until(d => !ExistePeliculaEnTabla(d));

            Assert.That(
                ExistePeliculaEnTabla(driver),
                Is.False
            );
        }

        [Test]
        public void EliminarPelicula_CancelarEliminacion_ConservaRegistro()
        {
            AbrirCatalogo();

            CrearPeliculaDePrueba();

            IWebElement fila = BuscarFila(TituloPrueba);

            IWebElement botonEliminar = fila.FindElement(
                By.XPath(".//button[normalize-space()='Eliminar']")
            );

            PrepararBotonEliminar(botonEliminar);

            botonEliminar.Click();

            EsperarModalAbierto();

            driver.FindElement(
                By.Id("cancelDeleteModal")
            ).Click();

            EsperarModalCerrado();

            wait.Until(d => ExistePeliculaEnTabla(d));

            Assert.That(
                ExistePeliculaEnTabla(driver),
                Is.True
            );
        }

        [Test]
        public void EliminarPelicula_UnicoResultadoFiltrado_EliminaRegistro()
        {
            AbrirCatalogo();

            CrearPeliculaDePrueba();

            IWebElement busqueda = driver.FindElement(
                By.Id("catalogSearchInput")
            );

            busqueda.SendKeys(TituloPrueba);

            wait.Until(d => ExistePeliculaEnTabla(d));

            IWebElement fila = BuscarFila(TituloPrueba);

            IWebElement botonEliminar = fila.FindElement(
                By.XPath(".//button[normalize-space()='Eliminar']")
            );

            PrepararBotonEliminar(botonEliminar);

            botonEliminar.Click();

            EsperarModalAbierto();

            driver.FindElement(
                By.Id("confirmDeleteButton")
            ).Click();

            wait.Until(d => !ExistePeliculaEnTabla(d));

            Assert.That(
                ExistePeliculaEnTabla(driver),
                Is.False
            );
        }

        private void PrepararBotonEliminar(IWebElement botonEliminar)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                document.documentElement.style.scrollBehavior = 'auto';
                document.body.style.scrollBehavior = 'auto';

                arguments[0].scrollIntoView({
                    block: 'center',
                    behavior: 'instant'
                });
            ", botonEliminar);

            wait.Until(d =>
                (bool)((IJavaScriptExecutor)d).ExecuteScript(@"
                    let rect = arguments[0].getBoundingClientRect();

                    return rect.top >= 0 &&
                           rect.bottom <= window.innerHeight;
                ", botonEliminar)
            );
        }

        private void EsperarModalAbierto()
        {
            wait.Until(d =>
                d.FindElement(By.Id("deleteModalBackdrop"))
                    .GetAttribute("class")!
                    .Contains("is-open")
            );
        }

        private bool ExistePeliculaEnTabla(IWebDriver d)
        {
            try
            {
                var filas = d.FindElements(
                    By.CssSelector("#moviesTableBody tr")
                );

                foreach (var fila in filas)
                {
                    var celdas = fila.FindElements(By.TagName("td"));

                    if (celdas.Count > 0 &&
                        celdas[0].Text.Contains(TituloPrueba))
                    {
                        return true;
                    }
                }

                return false;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        }
    }
}
