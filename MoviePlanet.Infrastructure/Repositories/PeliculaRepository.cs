
using MoviePlanet.Application.Interfaces;
using MoviePlanet.Domain.Entities;
using MoviePlanet.Infrastructure.Data;

namespace MoviePlanet.Infrastructure.Repositories
{
    public class PeliculaRepository : IPeliculaRepository
    {
        private readonly MoviePlanetDbContext _context;

        public PeliculaRepository(MoviePlanetDbContext context)
        {
            _context = context;
        }

        public Pelicula Crear(Pelicula pelicula, string userId)
        {
            pelicula.UserId = userId;

            _context.Peliculas.Add(pelicula);
            _context.SaveChanges();

            return pelicula;
        }

        public List<Pelicula> Mostrar(string userId)
        {
            return _context.Peliculas
                .Where(p => p.UserId == userId)
                .ToList();
        }

        public Pelicula? GetById(int id, string userId)
        {
            return _context.Peliculas.FirstOrDefault(
                p => p.Id == id && p.UserId == userId
            );
        }

        public Pelicula? Actualizar(Pelicula pelicula, string userId)
        {
            var peliculaExistente = _context.Peliculas.FirstOrDefault(
                p => p.Id == pelicula.Id && p.UserId == userId
            );

            if (peliculaExistente == null)
                return null;

            peliculaExistente.Titulo = pelicula.Titulo;
            peliculaExistente.Descripcion = pelicula.Descripcion;
            peliculaExistente.Genero = pelicula.Genero;
            peliculaExistente.FechaDeSalida = pelicula.FechaDeSalida;
            peliculaExistente.Duracion = pelicula.Duracion;
            peliculaExistente.Rating = pelicula.Rating;

            _context.SaveChanges();

            return peliculaExistente;
        }

        public bool Eliminar(int id, string userId)
        {
            var pelicula = _context.Peliculas.FirstOrDefault(
                p => p.Id == id && p.UserId == userId
            );

            if (pelicula == null)
                return false;

            _context.Peliculas.Remove(pelicula);
            _context.SaveChanges();

            return true;
        }
    }
}
