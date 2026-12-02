
using MoviePlanet.Application.Interfaces;
using MoviePlanet.Domain.Entities;

namespace MoviePlanet.Application.Services
{
    public class PeliculaService
    {
        private readonly IPeliculaRepository peliRepo;

        public PeliculaService(IPeliculaRepository peliRepository)
        {
            peliRepo = peliRepository;
        }

        public Pelicula CrearPelicula(Pelicula pelicula, string userId)
        {
            if (string.IsNullOrWhiteSpace(pelicula.Titulo))
            {
                throw new ArgumentException("El titulo es necesario para registrar");
            }

            return peliRepo.Crear(pelicula, userId);
        }

        public List<Pelicula> MostrarPeliculas(string userId)
        {
            return peliRepo.Mostrar(userId);
        }

        public Pelicula? GetPeliculaById(int id, string userId)
        {
            return peliRepo.GetById(id, userId);
        }

        public Pelicula? ActualizarPelicula(Pelicula pelicula, string userId)
        {
            if (string.IsNullOrWhiteSpace(pelicula.Titulo))
            {
                throw new ArgumentException("El titulo es obligatorio para registrar la pelicula");
            }

            return peliRepo.Actualizar(pelicula, userId);
        }

        public bool EliminarPelicula(int id, string userId)
        {
            return peliRepo.Eliminar(id, userId);
        }
    }
}
