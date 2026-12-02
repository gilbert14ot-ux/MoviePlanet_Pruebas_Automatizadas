using MoviePlanet.Tests.Base;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MoviePlanet.Tests.Tests
{
    [TestFixture]
    public class CrearPeliculaTests : PeliculaTestBase
    {
        [Test]
        public void CrearPelicula_DatosCorrectos_RegistraPelicula()
        {
            AbrirCatalogo();
            AbrirFormulario();

            CompletarFormulario(TituloPrueba);

            driver.FindElement(By.Id("saveMovieButton")).Click();

            wait.Until(d => BuscarFila(TituloPrueba) != null);

            Assert.That(
                BuscarFila(TituloPrueba),
                Is.Not.Null
            );
        }

        [Test]
        public void CrearPelicula_SinTitulo_NoPermiteGuardar()
        {
            AbrirCatalogo();
            AbrirFormulario();

            CompletarFormulario("");

            driver.FindElement(By.Id("saveMovieButton")).Click();

            bool formularioValido = (bool)
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "return document.getElementById('movieForm').checkValidity();"
                );

            Assert.That(formularioValido, Is.False);
        }

        [Test]
        public void CrearPelicula_ValoresMinimosPermitidos_RegistraPelicula()
        {
            AbrirCatalogo();
            AbrirFormulario();

            CompletarFormulario(
                TituloPrueba,
                "Drama",
                "1888",
                "1",
                "0"
            );

            driver.FindElement(By.Id("saveMovieButton")).Click();

            wait.Until(d => BuscarFila(TituloPrueba) != null);

            Assert.That(
                BuscarFila(TituloPrueba),
                Is.Not.Null
            );
        }
    }
}
