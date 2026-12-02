
using MoviePlanet.Tests.Base;
using NUnit.Framework;
using OpenQA.Selenium;

namespace MoviePlanet.Tests.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class EditarPeliculaTests : PeliculaTestBase
    {
        [Test]
        public void EditarPelicula_DatosCorrectos_ActualizaInformacion()
        {
            AbrirCatalogo();

            CrearPeliculaDePrueba();

            AbrirEdicion(TituloPrueba);

            string nuevoTitulo = TituloPrueba + "_Editada";

            CompletarFormulario(nuevoTitulo);

            driver.FindElement(By.Id("saveMovieButton")).Click();

            wait.Until(d => BuscarFila(nuevoTitulo) != null);

            Assert.That(
                BuscarFila(nuevoTitulo),
                Is.Not.Null
            );
        }

        [Test]
        public void EditarPelicula_SinTitulo_NoPermiteGuardar()
        {
            AbrirCatalogo();

            CrearPeliculaDePrueba();

            AbrirEdicion(TituloPrueba);

            driver.FindElement(By.Id("movieTitulo")).Clear();

            driver.FindElement(By.Id("saveMovieButton")).Click();

            bool formularioValido = (bool)
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "return document.getElementById('movieForm').checkValidity();"
                );

            Assert.That(formularioValido, Is.False);
        }

        [Test]
        public void EditarPelicula_ValoresMaximosPermitidos_ActualizaInformacion()
        {
            AbrirCatalogo();

            CrearPeliculaDePrueba();

            AbrirEdicion(TituloPrueba);

            CompletarFormulario(
                TituloPrueba,
                "Acción",
                "2100",
                "999",
                "10"
            );

            driver.FindElement(By.Id("saveMovieButton")).Click();

            wait.Until(d =>
                !d.FindElement(By.Id("movieModalBackdrop"))
                    .GetAttribute("class")!.Contains("is-open")
            );

            Assert.That(
                BuscarFila(TituloPrueba),
                Is.Not.Null
            );
        }

        private void AbrirEdicion(string titulo)
        {
            IWebElement fila = BuscarFila(titulo);

            IWebElement botonEditar = fila.FindElement(
                By.XPath(".//button[normalize-space()='Editar']")
            );

            ((IJavaScriptExecutor)driver).ExecuteScript(@"
                document.documentElement.style.scrollBehavior = 'auto';
                document.body.style.scrollBehavior = 'auto';

                arguments[0].scrollIntoView({
                    block: 'center',
                    behavior: 'instant'
                });
            ", botonEditar);

            wait.Until(d =>
                (bool)((IJavaScriptExecutor)d).ExecuteScript(@"
                    let rect = arguments[0].getBoundingClientRect();

                    return rect.top >= 0 &&
                           rect.bottom <= window.innerHeight;
                ", botonEditar)
            );

            botonEditar.Click();

            wait.Until(d =>
                d.FindElement(By.Id("movieModalBackdrop"))
                    .GetAttribute("class")!.Contains("is-open")
            );
        }
    }
}
