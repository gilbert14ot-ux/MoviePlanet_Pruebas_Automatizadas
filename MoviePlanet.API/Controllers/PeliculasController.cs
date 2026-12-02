
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MoviePlanet.Application.Services;
using MoviePlanet.Domain.Entities;

namespace MoviePlanet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PeliculasController : ControllerBase
    {
        private readonly PeliculaService _peliService;

        public PeliculasController(PeliculaService peliService)
        {
            _peliService = peliService;
        }

        private string ObtenerUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
        }

        [HttpPost]
        public IActionResult CrearPeliculas(Pelicula pelicula)
        {
            try
            {
                var userId = ObtenerUserId();

                var crearPelicula = _peliService.CrearPelicula(
                    pelicula, userId
                );

                return CreatedAtAction(
                    nameof(GetPeliculasById),
                    new { id = crearPelicula.Id },
                    crearPelicula
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult MostrarPeliculas()
        {
            var userId = ObtenerUserId();

            var peliculas = _peliService.MostrarPeliculas(userId);

            return Ok(peliculas);
        }

        [HttpGet("{id}")]
        public IActionResult GetPeliculasById(int id)
        {
            var userId = ObtenerUserId();

            var pelicula = _peliService.GetPeliculaById(id, userId);

            if (pelicula == null)
            {
                return NotFound(new { message = "Pelicula no encontrada" });
            }

            return Ok(pelicula);
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarPeliculas(int id, Pelicula pelicula)
        {
            if (id != pelicula.Id)
            {
                return BadRequest(new
                {
                    message = "El ID ingresado no coincide con el ID de la pelicula"
                });
            }

            try
            {
                var userId = ObtenerUserId();

                var actualizarPelicula = _peliService.ActualizarPelicula(
                    pelicula, userId
                );

                if (actualizarPelicula == null)
                {
                    return NotFound(new { message = "Pelicula no encontrada." });
                }

                return Ok(actualizarPelicula);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarPelicula(int id)
        {
            var userId = ObtenerUserId();

            var eliminar = _peliService.EliminarPelicula(id, userId);

            if (!eliminar)
            {
                return NotFound(new { message = "Pelicula no encontrada" });
            }

            return NoContent();
        }
    }
}
