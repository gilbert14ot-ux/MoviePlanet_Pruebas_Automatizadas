using NUnit.Framework;
using OpenQA.Selenium;
using MoviePlanet.Tests.Base;

namespace MoviePlanet.Tests.Tests
{
    [TestFixture]
    public class LoginTests : BaseTest
    {
        [Test]
        public void Login_CredencialesCorrectas_AccedeAlDashboard()
        {
            IniciarSesion();

            Assert.That(
                driver.Url,
                Does.Contain("dashboard.html")
            );

            Assert.That(
                driver.FindElement(By.Id("userEmail")).Text,
                Is.Not.Empty
            );
        }

        [Test]
        public void Login_ContrasenaIncorrecta_MuestraError()
        {
            driver.FindElement(By.Id("email")).SendKeys(Email);

            driver.FindElement(By.Id("password"))
                .SendKeys("ContrasenaIncorrecta123!");

            driver.FindElement(
                By.CssSelector("#loginForm button[type='submit']")
            ).Click();

            wait.Until(d =>
                !string.IsNullOrWhiteSpace(
                    d.FindElement(By.Id("loginMessage")).Text
                )
            );

            Assert.That(
                driver.FindElement(By.Id("loginMessage")).Text,
                Is.Not.Empty
            );

            Assert.That(
                driver.Url,
                Does.Not.Contain("dashboard.html")
            );
        }

        [Test]
        public void Login_CorreoFormatoIncorrecto_NoPermiteEnviar()
        {
            driver.FindElement(By.Id("email"))
                .SendKeys("correoIncorrecto");

            driver.FindElement(By.Id("password"))
                .SendKeys(Password);

            bool formularioValido = (bool)
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "return document.getElementById('loginForm').checkValidity();"
                );

            Assert.That(formularioValido, Is.False);
        }
    }
}
