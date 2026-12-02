using MoviePlanet.Tests.Base;
using NUnit.Framework;

namespace MoviePlanet.Tests
{
    [SetUpFixture]
    public class ReporteGlobal
    {
        [OneTimeSetUp]
        public void IniciarReporte()
        {
            ReporteManager.Inicializar();
        }

        [OneTimeTearDown]
        public void CerrarReporte()
        {
            ReporteManager.Finalizar();
        }
    }
}