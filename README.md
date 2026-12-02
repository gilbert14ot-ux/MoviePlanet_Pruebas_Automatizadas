# MoviePlanet_Pruebas_Automatizadas
Aplicación web para la gestión de un catálogo de películas, desarrollada en C# utilizando ASP.NET Core Web API. Cuenta con una interfaz web que permite a los usuarios iniciar sesión y administrar las películas mediante diferentes operaciones.

El proyecto también incluye pruebas automatizadas para verificar el funcionamiento de sus principales funcionalidades.

# Tecnologías utilizadas:

- C#
- ASP.NET Core Web API
- .NET
- Entity Framework Core
- SQLite
- JWT
- HTML
- CSS
- JavaScript
- Swagger
- Selenium WebDriver
- NUnit
- ExtentReports

# Arquitectura del proyecto

El proyecto utiliza una arquitectura de tres capas para organizar las responsabilidades:

MoviePlanet.API: contiene los controladores y los endpoints de la API.
MoviePlanet.Application: contiene las interfaces, repositorios y servicios que gestionan la lógica de la aplicación.
MoviePlanet.Domain: contiene las entidades del sistema.
moviePlanet.Test: Contiene las pruebas automaticas del proyecto. 

# Funcionalidades

La aplicación permite realizar las siguientes operaciones:

- Inicio de sesión de usuarios.
- Visualización del catálogo de películas.
- Búsqueda de películas.
- Registro de nuevas películas.
- Edición de películas existentes.
- Eliminación de películas.
- Validación de formularios.

La API permite realizar estas operaciones:

| Metodo HTTP | Endpoint | Descripcion |
| --- | --- | --- |
| POST | /api/Peliculas | Crear una pelicula |
| GET | /api/Peliculas | Obtener todas las peliculas |
| GET | /api/Peliculas/{id} | Obtener una pelicula por su ID |
| PUT | /api/Peliculas/{id} | Actualizar una pelicula |
| DELETE | /api/Peliculas/{id} | Eliminar una pelicula | 

# Pruebas automatizadas

El proyecto cuenta con un conjunto de 15 pruebas automatizadas, desarrolladas utilizando Selenium WebDriver y NUnit.

Estas pruebas permiten verificar diferentes escenarios de funcionamiento, incluyendo:

- Inicio de sesión.
- Creación de películas.
- Edición de películas.
- Eliminación de películas.
- Validación de datos.
- Búsqueda de películas.

También se utiliza ExtentReports para generar reportes HTML con los resultados de las pruebas y guardar capturas de pantalla como evidencia de ejecución.
