using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoviePlanet.Domain.Entities;
using MoviePlanet.Infrastructure.Identity;

namespace MoviePlanet.Infrastructure.Data
{
    public class MoviePlanetDbContext : IdentityDbContext<ApplicationUser>
    {
        public MoviePlanetDbContext(
            DbContextOptions<MoviePlanetDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pelicula> Peliculas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Pelicula>()
                .HasOne<ApplicationUser>()
                .WithMany(u => u.Peliculas)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
