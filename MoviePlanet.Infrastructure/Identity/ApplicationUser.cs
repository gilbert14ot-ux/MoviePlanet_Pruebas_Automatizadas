using Microsoft.AspNetCore.Identity;
using MoviePlanet.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoviePlanet.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Pelicula> Peliculas { get; set; }
            = new List<Pelicula>();
    }
}
