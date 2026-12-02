using MoviePlanet.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoviePlanet.Application.Interfaces
{
    public interface IPeliculaRepository
    {
        Pelicula Crear(Pelicula pelicula, string userId);
        List<Pelicula> Mostrar(string userId);
        Pelicula? GetById(int id, string userId);
        Pelicula? Actualizar(Pelicula pelicula, string userId);
        bool Eliminar(int id, string userId);
    }
}
