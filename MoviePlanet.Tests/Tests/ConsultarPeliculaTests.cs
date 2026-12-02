using MoviePlanet.Tests.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MoviePlanet.Tests.Tests
{
    [TestFixture]
    public class ConsultarPeliculaTests : PeliculaTestBase
    {
        [Test]
        public void ConsultarPelicula_PeliculaExistente_ApareceEnCatalogo()
        {
            AbrirCatalogo();

            CrearPeliculaDePrueba();

            Assert.That(
                BuscarFila(TituloPrueba),
                Is.Not.Null
            );
        }

        [Test]
        public void ConsultarPelicula_BusquedaInexistente_MuestraResultadoVacio()
        {
            AbrirCatalogo();

            string busqueda = "NoExiste_" + Guid.NewGuid();

            driver.FindElement(By.Id("catalogSearchInput"))
                .SendKeys(busqueda);

            wait.Until(d =>
                d.FindElement(By.Id("catalogCountLabel"))
                    .Text.Contains("Mostrando 0")
            );

            Assert.That(
                driver.FindElement(By.Id("catalogCountLabel")).Text,
                Does.Contain("Mostrando 0")
            );
        }

        [Test]
        public void ConsultarPelicula_BusquedaVacia_MuestraCatalogoCompleto()
        {
            AbrirCatalogo();

            CrearPeliculaDePrueba();

            var busqueda = driver.FindElement(
                By.Id("catalogSearchInput")
            );

            busqueda.Clear();

            wait.Until(d => BuscarFila(TituloPrueba) != null);

            Assert.That(
                BuscarFila(TituloPrueba),
                Is.Not.Null
            );
        }
    }
}
